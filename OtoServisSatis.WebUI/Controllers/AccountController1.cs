using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Controllers
{
    public class AccountController1 : Controller
    {
        private readonly IService<Kullanici> _service;
        private readonly IService<Rol> _serviceRol;
     
        public AccountController1(IService<Kullanici> service, IService<Rol> serviceRol)
        {
            _service = service;
            _serviceRol = serviceRol;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET: AccountController1/Register
        public async Task<IActionResult> Register()
        {
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id", "Adi");
            return View();
        }

        // POST: AccountController1/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                try
                {
   
                    if (kullanici.RolId == 0)
                    {
          
                        kullanici.RolId = 2;
                    }
                    
                    kullanici.AktifMi = true;
                    kullanici.EklemeTarihi = DateTime.Now;

                    await _service.AddAsync(kullanici);
                    await _service.SaveAsync();
                    return RedirectToAction("Index", "Home");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Kayıt başarısız: " + ex.Message);
                }
            }

            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id", "Adi", kullanici.RolId);
            return View(kullanici);
        }
        // GET: AccountController1/Login
        public IActionResult Login()
        {
            return View();
        }


        // POST: AccountController1/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(sifre))
            {
                ModelState.AddModelError("", "Email ve şifre alanları boş bırakılamaz!");
                return View();
            }

            try
            {
                var kullanici = _service.Get(K => K.Email == email && K.Sifre == sifre && K.AktifMi == true);

                if (kullanici == null)
                {
                    ModelState.AddModelError("", "Email veya şifre hatalı!");
                    return View();
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, kullanici.Adi),
                    new Claim(ClaimTypes.Email, kullanici.Email),
                    new Claim(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
                    new Claim("Role", kullanici.Rol?.Adi ?? "User")
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity), authProperties);

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Giriş yapılırken bir hata oluştu: {ex.Message}");
                return View();
            }
        }



    }
}
