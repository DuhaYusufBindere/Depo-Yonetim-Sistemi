using Microsoft.EntityFrameworkCore;
using MeCode_Proje;
using MeCode_Proje.Data; // ApplicationDbContext'ın bulunduğu namespace
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext (MySQL bağlantısı)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
    new MySqlServerVersion(new Version(8, 0, 21))));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Session servisini ekle
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30 dakika
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "DepoMaster.Session";
});

var app = builder.Build();

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); // 🔑 kimlik doğrulama
app.UseAuthorization();
app.UseSession();

// MVC Routing - En basit yaklaşım

// DEFAULT ROUTE - İlk sırada olsun
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Özel rotalar
app.MapControllerRoute(
    name: "Login",
    pattern: "Login",
    defaults: new { controller = "Auth", action = "Login" });

app.MapControllerRoute(
    name: "Auth",
    pattern: "Auth/{action=Login}",
    defaults: new { controller = "Auth" });

app.MapControllerRoute(
    name: "Hakkimizda",
    pattern: "Hakkimizda",
    defaults: new { controller = "Hakkimizda", action = "Index" });

app.MapControllerRoute(
    name: "Tarihce",
    pattern: "Tarihce",
    defaults: new { controller = "Tarihce", action = "Index" });

app.MapControllerRoute(
    name: "Paketler",
    pattern: "Paketler",
    defaults: new { controller = "Paketler", action = "Index" });

app.MapControllerRoute(
    name: "Test",
    pattern: "Test",
    defaults: new { controller = "Test", action = "TestConnection" });

app.Run();