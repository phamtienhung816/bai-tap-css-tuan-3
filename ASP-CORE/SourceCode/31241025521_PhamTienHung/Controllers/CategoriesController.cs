using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241025521_PhamTienHung.Data;
using _31241025521_PhamTienHung.Models;
namespace _31241025521_PhamTienHung.Controllers;

[Authorize(Roles="Admin")]
public class CategoriesController(ApplicationDbContext db) : Controller {
    public async Task<IActionResult> Index() => View(await db.Categories.Include(c=>c.Products).OrderBy(c=>c.Id).ToListAsync());
    public IActionResult Create()=>View("Form",new Category());
    public async Task<IActionResult> Edit(int id) {var c=await db.Categories.FindAsync(id); return c==null?NotFound():View("Form",c);}
    public async Task<IActionResult> Details(int id) {var c=await db.Categories.Include(c=>c.Products).FirstOrDefaultAsync(x=>x.Id==id);return c==null?NotFound():View(c);}
    [HttpPost] public async Task<IActionResult> Save(int id,[Bind("Name")] Category input) {
        input.Id=id;input.Name=input.Name?.Trim();
        if(await db.Categories.AnyAsync(x=>x.Name==input.Name && x.Id!=id)) ModelState.AddModelError("Name","Tên thể loại đã tồn tại.");
        if(!ModelState.IsValid) return View("Form",input);
        var c=id==0?new Category():await db.Categories.FindAsync(id);if(c==null)return NotFound();
        c.Name=input.Name; if(id==0)db.Categories.Add(c);
        await db.SaveChangesAsync();return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id) {var c=await db.Categories.FindAsync(id);return c==null?NotFound():View(c);}
    [HttpPost,ActionName("Delete")] public async Task<IActionResult> DeleteConfirmed(int id) {
        var c=await db.Categories.FindAsync(id);if(c==null)return NotFound();
        if(await db.Products.AnyAsync(p=>p.CategoryId==id)) TempData["Notice"]="Hãy chuyển các sản phẩm sang thể loại khác trước khi xóa.";
        else{db.Categories.Remove(c);await db.SaveChangesAsync();}
        return RedirectToAction(nameof(Index));
    }
}