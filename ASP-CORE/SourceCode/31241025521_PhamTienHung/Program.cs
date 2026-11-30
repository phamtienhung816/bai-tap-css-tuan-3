using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _31241025521_PhamTienHung.Data;
using _31241025521_PhamTienHung.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Thiếu cấu hình SQL Server.");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDefaultIdentity<IdentityUser>(o => o.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => {
    o.Cookie.HttpOnly = true; o.Cookie.IsEssential = true;
    o.IdleTimeout = TimeSpan.FromMinutes(45);
});
builder.Services.AddControllersWithViews(options => options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddScoped<ReceiptMailer>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default","{controller=Shop}/{action=Index}/{id?}");
app.MapRazorPages();
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (builder.Configuration.GetValue<bool>("Database:Bootstrap")) {
        await db.Database.MigrateAsync();
        await CatalogSeed.Initialize(db);
    }
    var email=builder.Configuration["Admin:Email"];
    var password=builder.Configuration["Admin:InitialPassword"];
    if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password)) {
        var users=scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync("Admin")) await roles.CreateAsync(new("Admin"));
        if (await users.FindByEmailAsync(email) == null) {
            var u=new IdentityUser {UserName=email,Email=email,EmailConfirmed=true};
            var result=await users.CreateAsync(u,password);
            if (!result.Succeeded) throw new InvalidOperationException("Không tạo được quản trị viên.");
            await users.AddToRoleAsync(u,"Admin");
        }
    }
}
app.Run();