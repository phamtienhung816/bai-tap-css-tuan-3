using Microsoft.EntityFrameworkCore;
using _31241025521_PhamTienHung.Models;
namespace _31241025521_PhamTienHung.Data;

public static class CatalogSeed {
    public static async Task Initialize(ApplicationDbContext db) {
        if (await db.Categories.AnyAsync()) return;
        var paper = new Category {Name="Sổ tay"};
        var pen = new Category {Name="Bút viết"};
        var desk = new Category {Name="Phụ kiện"};
        var date = DateTime.Today;
        Product Item(Category c,string n,int price,string picture,string description,int stars) => new() {
            Category=c, Name=n, Price=price, PicturePath="/images/"+picture+".jpg",
            Description=description, ReleaseDate=date, Rating=stars
        };
        db.Products.AddRange(
            Item(paper,"Sổ vải Rêu",128000,"reu","Bìa vải xanh rêu in nhành lá ánh kim. Ruột giấy ngà A5, 160 trang chấm mờ cho những ngày viết dài.",5),
            Item(paper,"Sổ lò xo Đất Nung",68000,"dat","Sổ bỏ túi bìa đất nung, gáy xoắn mở phẳng để ghi nhanh ý tưởng.",4),
            Item(pen,"Bút máy Lá Non",245000,"la","Thân bút xanh lá đậm, ngòi mảnh màu vàng và nắp cài kim loại.",5),
            Item(pen,"Bộ chì Gỗ Tuyết Tùng",39000,"chi","Ba bút chì gỗ thân mộc, ruột graphite HB cho ký họa và ghi chú.",4),
            Item(desk,"Túi bút Nắng Mật",89000,"tui","Túi vải canvas vàng mật ong, khóa kéo đồng và đáy rộng để đựng bút.",5),
            Item(desk,"Khay bút Óc Chó",156000,"khay","Khay gỗ óc chó có hai rãnh đặt bút, hoàn thiện dầu mờ để giữ vân gỗ.",5));
        await db.SaveChangesAsync();
    }
}