using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{

    [Area("Admin"),Authorize(Policy="AdminPolicy")]
    public class BrandsController : Controller
    {
        private readonly IService<Marka> _service;  // MARKA HATASI ALDIK


        public BrandsController(IService<Marka> service)
        {
            _service = service;
        } // yapıcı metot

        // GET: BrandsController
        public async Task<ActionResult> Index()
        {
            try
            {
                var model = await _service.GetAllAsync();
                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Brands Index Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                TempData["Error"] = $"Hata oluştu: {ex.Message}";
                return View(new List<Marka>());
            }
        }

        // GET: BrandsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: BrandsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BrandsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Marka marka)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _service.AddAsync(marka);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Hata Oluştu: {ex.Message}");
            }
            return View(marka);
        }

        // GET: BrandsController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var model = await _service.FindAsync(id);
            return View(model);
        }

        // POST: BrandsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Marka marka)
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
                existing.Adi = marka.Adi;

                _service.Update(existing);
                await _service.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Hata Oluştu: {ex.Message}");
            }
            return View(marka);
        }

        // GET: BrandsController/Delete/5
        public async Task<ActionResult> DeleteAsync(int id)
        {
            var model = await _service.FindAsync(id); // silinecek olan markayı buluyoruz
            return View();
        }

        // POST: BrandsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAsync(int id, Marka marka)
        {
            try
            {
               _service.Delete(marka);
              _service.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
             ModelState.AddModelError("", "Hata Oluştu");
            }
            return View(marka); // marka gönderiyoruz ki silme işlemi başarısız olursa tekrar silme sayfasına dönsün
        }
    }
}
