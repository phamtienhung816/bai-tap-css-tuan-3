using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241025521_PhamTienHung.Data;
using _31241025521_PhamTienHung.Extension;
using _31241025521_PhamTienHung.Models;
using _31241025521_PhamTienHung.Services;
namespace _31241025521_PhamTienHung.Controllers;

public class ShopController(ApplicationDbContext db, ReceiptMailer mailer) : Controller {
    public async Task<IActionResult> Index(int? category) {
        ViewBag.Categories = await db.Categories.AsNoTracking().OrderBy(c=>c.Id).ToListAsync();
        ViewBag.Selected = category;
        var products=db.Products.AsNoTracking().Include(p=>p.Category).AsQueryable();
        if (category.HasValue) products=products.Where(p=>p.CategoryId==category);
        return View(await products.OrderBy(p=>p.Id).ToListAsync());
    }
    public async Task<IActionResult> Details(int id) {
        var p=await db.Products.AsNoTracking().Include(p=>p.Category).FirstOrDefaultAsync(p=>p.Id==id);
        return p==null ? NotFound() : View(p);
    }
    [HttpPost] public async Task<IActionResult> Add(int id) {
        if (!await db.Products.AnyAsync(p=>p.Id==id)) return NotFound();
        var cart=HttpContext.Session.ReadCart();
        cart[id]=Math.Min(99,cart.GetValueOrDefault(id)+1);
        HttpContext.Session.SaveCart(cart);
        return RedirectToAction(nameof(Cart));
    }
    [HttpPost] public IActionResult Change(int id,int quantity) {
        var cart=HttpContext.Session.ReadCart();
        if (!cart.ContainsKey(id) || quantity is <0 or >99) return BadRequest();
        if (quantity==0) cart.Remove(id); else cart[id]=quantity;
        HttpContext.Session.SaveCart(cart);
        return RedirectToAction(nameof(Cart));
    }
    private async Task<List<CartRow>> Items() {
        var cart=HttpContext.Session.ReadCart(); var ids=cart.Keys.ToList();
        var products=await db.Products.AsNoTracking().Where(p=>ids.Contains(p.Id)).OrderBy(p=>p.Id).ToListAsync();
        return products.Select(p=>new CartRow(p,cart[p.Id])).ToList();
    }
    public async Task<IActionResult> Cart() => View(await Items());
    public async Task<IActionResult> Checkout() {
        var rows=await Items(); if(rows.Count==0) return RedirectToAction(nameof(Cart));
        var key=HttpContext.Session.GetString("CheckoutKey") ?? Guid.NewGuid().ToString();
        HttpContext.Session.SetString("CheckoutKey",key);
        ViewBag.Key=key; ViewBag.Rows=rows;
        return View(new ShippingDetail());
    }
    [HttpPost] public async Task<IActionResult> Checkout([Bind("Name,Email,Phone,Address")] ShippingDetail shipping, Guid key) {
        if (HttpContext.Session.GetString("LastOrder")==key.ToString()) return RedirectToAction(nameof(Thanks));
        var rows=await Items();
        if (rows.Count==0 || key.ToString()!=HttpContext.Session.GetString("CheckoutKey")) return RedirectToAction(nameof(Cart));
        ViewBag.Key=key; ViewBag.Rows=rows;
        if (!ModelState.IsValid) return View(shipping);
        var order=new SalesOrder {Reference=key,CreatedUtc=DateTime.UtcNow,ShippingDetail=shipping,Total=rows.Sum(r=>r.Subtotal),
            Lines=rows.Select(r=>new OrderLine {ProductId=r.Product.Id,ProductName=r.Product.Name,Quantity=r.Quantity,UnitPrice=r.Product.Price}).ToList()};
        bool saved=true;
        try {db.Orders.Add(order); await db.SaveChangesAsync();}
        catch(DbUpdateException) {
            if(!await db.Orders.AsNoTracking().AnyAsync(o=>o.Reference==key)) throw;
            saved=false;
        }
        HttpContext.Session.SaveCart([]); HttpContext.Session.SetString("LastOrder",key.ToString());
        if(saved) TempData["MailSent"]=await mailer.Send(order) ? "1" : "0";
        return RedirectToAction(nameof(Thanks));
    }
    public async Task<IActionResult> Thanks() {
        if(!Guid.TryParse(HttpContext.Session.GetString("LastOrder"),out var key)) return RedirectToAction(nameof(Index));
        var order=await db.Orders.Include(o=>o.Lines).FirstOrDefaultAsync(o=>o.Reference==key);
        return order==null ? NotFound() : View(order);
    }
}