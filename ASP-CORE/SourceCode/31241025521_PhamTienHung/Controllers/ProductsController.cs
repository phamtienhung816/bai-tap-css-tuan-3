using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241025521_PhamTienHung.Data;
using _31241025521_PhamTienHung.Models;
namespace _31241025521_PhamTienHung.Controllers;

[Authorize(Roles="Admin")]
public class ProductsController(ApplicationDbContext db,IWebHostEnvironment env) : Controller {
    public async Task<IActionResult> Index() => View(await db.Products.Include(p=>p.Category).OrderBy(p=>p.Id).ToListAsync());
    public IActionResult Details(int id) => RedirectToAction("Details","Shop",new {id});
    async Task<IActionResult> Form(Product p) {
        ViewBag.Types=new SelectList(await db.Categories.OrderBy(c=>c.Name).ToListAsync(),"Id","Name",p.CategoryId);
        return View("Form",p);
    }
    public async Task<IActionResult> Create() => await Form(new Product());
    public async Task<IActionResult> Edit(int id) {
        var p=await db.Products.FindAsync(id); return p==null ? NotFound() : await Form(p);
    }
    [HttpPost, RequestSizeLimit(3_000_000)]
    public async Task<IActionResult> Save(int id,[Bind("Name,Description,Price,Rating,ReleaseDate,CategoryId,PictureUpload")] Product input) {
        var p=id==0?new Product():await db.Products.FindAsync(id);
        if(p==null) return NotFound();
        if(!await db.Categories.AnyAsync(c=>c.Id==input.CategoryId)) ModelState.AddModelError("CategoryId","Hãy chọn một thể loại đang tồn tại.");
        if((id==0 || p.ReleaseDate.Date!=input.ReleaseDate.Date) && input.ReleaseDate.Date<DateTime.Today)
            ModelState.AddModelError("ReleaseDate","Ngày mở bán mới phải từ hôm nay trở đi.");
        input.Id=id; input.PicturePath=p.PicturePath;
        var upload=input.PictureUpload; string ext=null;
        if(upload!=null) {
            if(upload.Length is >0 and <=2097152) {
                using var s=upload.OpenReadStream(); var header=new byte[8]; int read=await s.ReadAtLeastAsync(header,8,false);
                if(read==8 && header.SequenceEqual(new byte[]{137,80,78,71,13,10,26,10})) ext=".png";
                else if(read>=3 && header[0]==255 && header[1]==216 && header[2]==255) ext=".jpg";
            }
            if(ext==null) ModelState.AddModelError("PictureUpload","Chọn ảnh JPG/PNG tối đa 2 MB.");
        }
        if(!ModelState.IsValid) return await Form(input);
        p.Name=input.Name.Trim(); p.Description=input.Description.Trim(); p.Price=input.Price;
        p.Rating=input.Rating; p.ReleaseDate=input.ReleaseDate; p.CategoryId=input.CategoryId;
        if(upload!=null) {
            var folder=Path.Combine(env.WebRootPath,"images","uploads");Directory.CreateDirectory(folder);
            var name=Guid.NewGuid().ToString("N")+ext;
            await using var output=System.IO.File.Create(Path.Combine(folder,name));await upload.CopyToAsync(output);
            p.PicturePath="/images/uploads/"+name;
        }
        if(id==0) db.Products.Add(p);
        await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id) {
        var p=await db.Products.Include(x=>x.Category).FirstOrDefaultAsync(x=>x.Id==id);
        return p==null?NotFound():View(p);
    }
    [HttpPost,ActionName("Delete")]public async Task<IActionResult> DeleteConfirmed(int id) {
        var p=await db.Products.FindAsync(id); if(p==null)return NotFound();
        if(await db.OrderLines.AnyAsync(l=>l.ProductId==id)) TempData["Notice"]="Sản phẩm đã có trong đơn hàng nên được giữ lại.";
        else {db.Products.Remove(p); await db.SaveChangesAsync();}
        return RedirectToAction(nameof(Index));
    }
}