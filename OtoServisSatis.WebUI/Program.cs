using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using OtoSatisServis.Data;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.Service.Concrete;
using Microsoft.AspNetCore.Authentication.Cookies;
using System;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<DatabaseContext>(options =>
    options
        .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
        .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
); //PROJEYE DAHİL EDER

builder.Services.AddTransient(typeof(IService<>), typeof(Service<>) ); //Yeni bir nesen oluşturur(AddTransient)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(x =>
{
    x.LoginPath = "/Admin/Login";
    x.AccessDeniedPath = "/AccessDenied";
    x.LogoutPath = "/Admin/Login/Logout";
    x.Cookie.Name = "AdminAuthCookie";
    x.Cookie.MaxAge = TimeSpan.FromDays(7);
    x.Cookie.IsEssential = true;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy => policy.RequireClaim("Role", "Admin"));
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();

app.MapControllerRoute(
    name: "login",
    pattern: "login",
    defaults: new { area = "Admin", controller = "Login", action = "Index" });

app.MapControllerRoute(
    name: "admin",
    pattern: "admin",
    defaults: new { area = "Admin", controller = "Main", action = "Index" });

app.MapControllerRoute(
    name: "adminArea",
    pattern: "{area:exists}/{controller=Main}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


// Database migration - Manuel olarak yapılmalı
// dotnet ef database update --project "../OtoSatisServis.Data"
// Bu kod production'da güvenlik riski oluşturabilir

app.Run();

//güncel hatalarım
//markanın ıd sini  çekiyor
//araçlara markayı çekip kaydetmiyor
//resimler araç kategorisine gelmiyor
//enctype="multipart/form-data"