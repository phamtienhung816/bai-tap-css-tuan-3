using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using _31241025521_PhamTienHung.Models;
namespace _31241025521_PhamTienHung.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options) {
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<SalesOrder> Orders => Set<SalesOrder>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<ShippingDetail> ShippingDetails => Set<ShippingDetail>();
    protected override void OnModelCreating(ModelBuilder model) {
        base.OnModelCreating(model);
        model.Entity<Product>().HasOne(p=>p.Category).WithMany(c=>c.Products)
            .HasForeignKey(p=>p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<OrderLine>().HasOne(l=>l.Product).WithMany()
            .HasForeignKey(l=>l.ProductId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<SalesOrder>().HasOne(o=>o.ShippingDetail).WithOne()
            .HasForeignKey<SalesOrder>(o=>o.ShippingDetailId);
    }
}