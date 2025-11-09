using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize]
    public class UsersController : Controller
    {
        private readonly IService<Kullanici> _service;
        private readonly IService<Rol> _serviceRol;

        public UsersController(IService<Kullanici> service, IService<Rol> serviceRol)
        {
            _service = service;
            _serviceRol = serviceRol;
        }

        // GET: UsersController/Details/5


        public async Task<ActionResult> Index()
        {
            var model =await _service.GetAllAsync();
            return View(model);
        }


        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UsersController/Create
        public async Task<ActionResult> Create()
        {
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(),"Id","Adi");
            return View();
        }

        // POST: UsersController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                try
                    {
                    await _service.AddAsync(kullanici);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Hata Oluştu");
                }
            }
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id", "Adi");
            return View(kullanici);
        }
   

        // GET: UsersController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var model = await _service.FindAsync(id);
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id", "Adi");
            return View(model);
        }

        // POST: UsersController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Mevcut entity'yi bul
                    var existing = await _service.FindAsync(id);
                    if (existing == null)
                    {
                        return NotFound();
                    }

                    // Property'leri güncelle
                    existing.Adi = kullanici.Adi;
                    existing.Soyadi = kullanici.Soyadi;
                    existing.Email = kullanici.Email;
                    existing.Telefon = kullanici.Telefon;
                    existing.Sifre = kullanici.Sifre;
                    existing.AktifMi = kullanici.AktifMi;
                    existing.RolId = kullanici.RolId;
                    existing.KullaniciAdi = kullanici.KullaniciAdi;

                    _service.Update(existing);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Hata Oluştu: {ex.Message}");
                }
            }
            ViewBag.RolId = new SelectList(await _serviceRol.GetAllAsync(), "Id", "Adi");
            return View(kullanici);
        }
   
        // GET: UsersController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var model = await _service.FindAsync(id);
            return View(model);
        }

        // POST: UsersController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, Kullanici kullanici)
        {

            try
            {
                _service.Delete(kullanici);
                await _service.SaveAsync();
                return RedirectToAction(nameof(Index));
               
            }
            catch
            {
                return View();
            }
        }
       
    }
}
