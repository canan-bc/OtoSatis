using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OtoSatisServis.Data;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Utils;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{

    [Area("Admin"), Authorize(Policy = "AdminPolicy")]
    public class CarsController : Controller
    {
        private readonly IService<Arac> _service;
        private readonly IService<Marka> _serviceMarka;
        private readonly DatabaseContext _context;

        public CarsController(IService<Arac> service, IService<Marka> serviceMarka, DatabaseContext context)
        {
            _service = service;
            _serviceMarka = serviceMarka;
            _context = context;
        }

        // GET: CarsController
        public async Task<IActionResult> Index()  
        {
            var model = await _context.Araclar.Include(a => a.Marka).ToListAsync();
            return View(model);
        }

        // GET: CarsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CarsController/Create
        public async Task<ActionResult> Create()
        {
            ViewBag.MarkaId = new SelectList(await _serviceMarka.GetAllAsync(),"Id","Adi"); 
           
            return View();
        }

        // GET: CarsController/Test
        public ActionResult Test()
        {
            return View();
        }

        // POST: CarsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Arac arac,IFormFile? Resim1, IFormFile? Resim2, IFormFile? Resim3)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if(Resim1 is not null && Resim1.Length > 0)
                    {
                        arac.Resim1 = await FileHelper.FileLoderAsync(Resim1,"/Img/Cars/");
                    }
                    if (Resim2 is not null && Resim2.Length > 0)
                    {
                        arac.Resim2 = await FileHelper.FileLoderAsync(Resim2, "/Img/Cars/");
                    }
                    if (Resim3 is not null && Resim3.Length > 0)
                    {
                        arac.Resim3 = await FileHelper.FileLoderAsync(Resim3, "/Img/Cars/");
                    }

                    await _service.AddAsync(arac);                      
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Hata oluştu: " + ex.Message);
                }
            }

            ViewBag.MarkaId = new SelectList(await _serviceMarka.GetAllAsync(), "Id", "Adi");
            return View(arac);
        }

        // GET: CarsController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var model = await _service.FindAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            ViewBag.MarkaId = new SelectList(await _serviceMarka.GetAllAsync(), "Id", "Adi", model.MarkaId);
            return View(model);
        }

        // POST: CarsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Arac arac, IFormFile Resim1, IFormFile Resim2, IFormFile Resim3)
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

                    // Resim yükleme işlemleri
                    if (Resim1 is not null && Resim1.Length > 0)
                    {
                        existing.Resim1 = await FileHelper.FileLoderAsync(Resim1, "/Img/Cars/");
                    }
                    if (Resim2 is not null && Resim2.Length > 0)
                    {
                        existing.Resim2 = await FileHelper.FileLoderAsync(Resim2, "/Img/Cars/");
                    }
                    if (Resim3 is not null && Resim3.Length > 0)
                    {
                        existing.Resim3 = await FileHelper.FileLoderAsync(Resim3, "/Img/Cars/");
                    }

                    // Property'leri güncelle
                    existing.MarkaId = arac.MarkaId;
                    existing.Renk = arac.Renk;
                    existing.Fiyati = arac.Fiyati;
                    existing.Modeli = arac.Modeli;
                    existing.KasaTipi = arac.KasaTipi;
                    existing.ModelYili = arac.ModelYili;
                    existing.SatistaMi = arac.SatistaMi;
                    existing.Notlar = arac.Notlar;

                    _service.Update(existing);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Edit Error: {ex.Message}");
                    ModelState.AddModelError("", $"Hata oluştu: {ex.Message}");
                }
            }
            
            ViewBag.MarkaId = new SelectList(await _serviceMarka.GetAllAsync(), "Id", "Adi", arac.MarkaId);
            return View(arac);
        }

        // GET: CarsController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var model = await _service.FindAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        // POST: CarsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, Arac arac)
        {
            try
            {
                var existing = await _service.FindAsync(id);
                if (existing == null)
                {
                    return NotFound();
                }

                _service.Delete(existing);
                await _service.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                
                ModelState.AddModelError("", $"Hata oluştu: {ex.Message}");
                var model = await _service.FindAsync(id);
                if (model == null)
                {
                    return NotFound();
                }
                return View(model);
            }
        }
    }
}
