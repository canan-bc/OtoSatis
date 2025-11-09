using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class CustomersController : Controller

    {

        private readonly IService<Musteri> _service;

        private readonly IService<Arac> _serviceArac;
        public CustomersController(IService<Musteri> service, IService<Arac> serviceArac)
        {
            _service = service;
            _serviceArac = serviceArac;
        }

        // GET: CostimorsController
        public async Task<ActionResult> IndexAsync()
        {
            var model= await _service.GetAllAsync();
            return View(model);
        }

        // GET: CostimorsController/Details/5
        public ActionResult Details(int id)
        {
           
            return View();
        }

        // GET: CostimorsController/Create
        public async Task<ActionResult> CreateAsync()
        {
            ViewBag.AracId = new SelectList(await _serviceArac.GetAllAsync(),"Id","Modeli");
            return View();
        }

        // POST: CostimorsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateAsync(Musteri musteri)
        {
            if(ModelState.IsValid) 
            {
                
                try
                {
                    await _service.AddAsync(musteri);
                    await _service.SaveAsync();                
                    return RedirectToAction(nameof(IndexAsync));
                }
                catch
                {
                    ModelState.AddModelError("","Hata oluştu");
                }

            }

            ViewBag.AracId = new SelectList(await _serviceArac.GetAllAsync(), "Id", "Modeli");
            return View(musteri);
        }

        // GET: CostimorsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CostimorsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(IndexAsync));
            }
            catch
            {
                return View();
            }
        }

        // GET: CostimorsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CostimorsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(IndexAsync));
            }
            catch
            {
                return View();
            }
        }
    }
}
