using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize]
    public class ServicesController : Controller
    {
        private readonly IService<Servis> _service;

        public ServicesController(IService<Servis> service)
        {
            _service = service;
        }



        // GET: ServicesController
        public async Task<ActionResult> Index()
        {
            var model = await _service.GetAllAsync();
            return View(model);
        }

        // GET: ServicesController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ServicesController/Create
        public  ActionResult Create()
        {         
            
            return View();
        }

        // POST: ServicesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Servis servis)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _service.AddAsync(servis);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Hata Oluştu: {ex.Message}");
                }
            }
            return View(servis);
        }

        // GET: ServicesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var model = await _service.FindAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        // POST: ServicesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Servis servis)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _service.FindAsync(id);
                    if (existing == null)
                    {
                        return NotFound();
                    }

                    existing.ServisGelisTarihi = servis.ServisGelisTarihi;
                    existing.AracSorunu = servis.AracSorunu;
                    existing.ServisUcreti = servis.ServisUcreti;
                    existing.ServisCikisTarihi = servis.ServisCikisTarihi;
                    existing.YapilanIslemler = servis.YapilanIslemler;
                    existing.GarantiKapsamındaMi = servis.GarantiKapsamındaMi;
                    existing.AracPlaka = servis.AracPlaka;
                    existing.Marka = servis.Marka;
                    existing.Model = servis.Model;
                    existing.KasaTipi = servis.KasaTipi;
                    existing.SaseNo = servis.SaseNo;
                    existing.Notlar = servis.Notlar;

                    _service.Update(existing);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Hata Oluştu: {ex.Message}");
                }
            }
            return View(servis);
        }

        // GET: ServicesController/Delete/5
        public async Task<ActionResult> Delete(int id)
        {
            var model = await _service.FindAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }

        // POST: ServicesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, Servis servis)
        {
            try
            {
                _service.Delete(servis);
                await _service.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Hata Oluştu: {ex.Message}");
                return View(servis);
            }
        }
    }
}
