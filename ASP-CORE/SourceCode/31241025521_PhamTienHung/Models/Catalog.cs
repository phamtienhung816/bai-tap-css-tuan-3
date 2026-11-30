using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
namespace _31241025521_PhamTienHung.Models;

[Index(nameof(Name), IsUnique = true)]
public class Category {
    public int Id { get; set; }
    [Required, StringLength(80), Display(Name="Tên thể loại")] public string Name { get; set; }
    public List<Product> Products { get; set; } = [];
}

public class Product {
    public int Id { get; set; }
    [Required, StringLength(120, MinimumLength=3), Display(Name="Tên sản phẩm")] public string Name { get; set; }
    [Required, StringLength(700), Display(Name="Mô tả")] public string Description { get; set; }
    [Precision(18,2), Range(5000, 100000000), Display(Name="Đơn giá (đ)")] public decimal Price { get; set; }
    [Range(1, 5), Display(Name="Đánh giá (1–5)")] public int Rating { get; set; } = 5;
    [DataType(DataType.Date), Display(Name="Ngày mở bán")] public DateTime ReleaseDate { get; set; } = DateTime.Today;
    [Range(1, int.MaxValue), Display(Name="Thể loại")] public int CategoryId { get; set; }
    public Category Category { get; set; }
    public string PicturePath { get; set; } = "/images/default.jpg";
    [NotMapped, Display(Name="Ảnh sản phẩm")] public IFormFile PictureUpload { get; set; }
}
public class ShippingDetail {
    public int Id { get; set; }
    [Required, StringLength(100), Display(Name="Người nhận")] public string Name { get; set; }
    [Required, EmailAddress, StringLength(160), Display(Name="Email xác nhận")] public string Email { get; set; }
    [Required, RegularExpression(@"^\+?[0-9 ()-]{9,16}$",ErrorMessage="Vui lòng nhập số điện thoại hợp lệ."), StringLength(17), Display(Name="Số điện thoại")] public string Phone { get; set; }
    [Required, StringLength(250), Display(Name="Địa chỉ nhận hàng")] public string Address { get; set; }
}
[Index(nameof(Reference), IsUnique = true)]
public class SalesOrder {
    public int Id { get; set; }
    public Guid Reference { get; set; }
    public DateTime CreatedUtc { get; set; }
    public int ShippingDetailId { get; set; }
    public ShippingDetail ShippingDetail { get; set; }
    [Precision(18,2)] public decimal Total { get; set; }
    public List<OrderLine> Lines { get; set; } = [];
}
public class OrderLine {
    public int Id { get; set; }
    public int SalesOrderId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    [StringLength(120)] public string ProductName { get; set; }
    [Precision(18,2)] public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
public record CartRow(Product Product,int Quantity) {
    public decimal Subtotal => Product.Price * Quantity;
}
public static class Money {
    public static string Format(decimal value) => value.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " đ";
}