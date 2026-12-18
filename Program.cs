using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerUygulamasi.Data;
using VeterinerUygulamasi.Models;
using VeterinerUygulamasi.Servisler;

var builder = WebApplication.CreateBuilder(args);

// MVC yapisinin eklenmesi
builder.Services.AddControllersWithViews();
// Servis katmani
builder.Services.AddScoped<KlinikServisi>();
builder.Services.AddScoped<HizmetServisi>();
builder.Services.AddScoped<VeterinerServisi>();
builder.Services.AddScoped<EvcilHayvanServisi>();
builder.Services.AddScoped<AsiServisi>();
builder.Services.AddScoped<RandevuServisi>();

// SQLite veritabani baglantisi
builder.Services.AddDbContext<VeritabaniContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity kullanici ve rol sistemi
builder.Services.AddIdentity<Kullanici, IdentityRole>(options =>
{
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<VeritabaniContext>()
.AddDefaultTokenProviders();

// Giris ve yetkisiz erisim adresleri
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.AccessDeniedPath = "/Hesap/YetkisizErisim";
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication().AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, VeterinerUygulamasi.Mcp.McpKimlik>("McpBasic", null);
builder.Services.AddAuthorization(o => o.AddPolicy("McpUye", p => p.AddAuthenticationSchemes("McpBasic").RequireRole("Uye")));
builder.Services.AddMcpServer().WithHttpTransport().WithToolsFromAssembly();
var app = builder.Build();

// Baslangic rollerinin ve admin hesabinin olusturulmasi
using (var kapsam = app.Services.CreateScope())
{
    await kapsam.ServiceProvider.GetRequiredService<VeritabaniContext>().Database.MigrateAsync();
    await BaslangicVerileri.OlusturAsync(kapsam.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

// Admin paneli icin Area rotasi
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Varsayilan MVC rotasi
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllers();
app.MapMcp("/mcp").RequireAuthorization("McpUye");
app.Run();
