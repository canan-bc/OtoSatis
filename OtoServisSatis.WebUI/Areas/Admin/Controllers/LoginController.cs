using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous] // Login sayfasına herkes erişebilir
    public class LoginController : Controller
    {
        private readonly IService<Kullanici> service;

        public LoginController(IService<Kullanici> service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            return View();
        }
        
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Index(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["Mesaj"] = "Email ve şifre alanları boş bırakılamaz!";
                return View();
            }

            try
            {
                var account = service.Get(K => K.Email == email && K.Sifre == password && K.AktifMi == true);
                
                if(account == null)
                {
                    TempData["Mesaj"] = "Email veya şifre hatalı!";
                    return View();
                }
                
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, account.Adi),
                    new Claim(ClaimTypes.Email, account.Email),
                    new Claim("Role", "Admin")
                };
                
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };
                
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                    new ClaimsPrincipal(claimsIdentity), authProperties);
                
                return Redirect("/Admin");
            }
            catch(Exception ex)
            {
                // Detaylı hata mesajı
                System.Diagnostics.Debug.WriteLine($"Login Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if(ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                TempData["Mesaj"] = $"Beklenmedik bir hata oluştu: {ex.Message}";
                return View();
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> Index(string inputEmail, string inputPassword)
        //{
        //    // Basit admin kontrolü
        //    //if (inputEmail == "admin@admin.com" && inputPassword == "admin123")
        //    //{
        //    //    // Claims oluştur
        //    //    var claims = new List<Claim>
        //    //    {
        //    //        new Claim(ClaimTypes.Name, "Admin"),
        //    //        new Claim(ClaimTypes.Email, inputEmail),
        //    //        new Claim(ClaimTypes.Role, "Admin")
        //    //    };

        //    //    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        //    //    var authProperties = new AuthenticationProperties
        //    //    {
        //    //        IsPersistent = true,
        //    //        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
        //    //    };

        //    //    // Cookie oluştur ve kullanıcıyı authenticate et
        //    //    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
        //    //        new ClaimsPrincipal(claimsIdentity), authProperties);

        //    //    // Başarılı giriş - Admin ana sayfaya yönlendir
        //    //    return RedirectToAction("Index", "Main", new { area = "Admin" });
        //    //}
        //    //else
        //    //{
        //    //    // Hatalı giriş
        //    //    ViewBag.ErrorMessage = "Email veya şifre hatalı!";
        //    //    return View();
        //    //}
        //}

        //[HttpPost]
        //public async Task<IActionResult> Logout()
        //{
        //    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        //    return RedirectToAction("Index", "Login", new { area = "Admin" });
        //}
        
    }
}
