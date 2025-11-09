using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore;
using OtoSatisServis.Data;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.Service.Concrete;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
); //PROJEYE DAHİL EDER

builder.Services.AddTransient(typeof(IService<>), typeof(Service<>) ); //Yeni bir nesen oluşturur(AddTransient)


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Login route - özel routing
app.MapControllerRoute(
    name: "login",
    pattern: "login",
    defaults: new { area = "Admin", controller = "Login", action = "Index" });

app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Main}/{action=Index}/{id?}");


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


// Ensure database is created and migrations are applied at startup
// Geçici olarak yorum satırına alındı - migration oluşturulduktan sonra tekrar aktif edilecek
// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
//     db.Database.Migrate();
// }

app.Run();
