using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{

    [Area("Admin")]
    public class CarsController : Controller
    {
        private readonly IService<Arac> _service;
        private readonly IService<Marka> _serviceMarka;

        public CarsController(IService<Arac> service, IService<Marka> serviceMarka)
        {
            _service = service;
            _serviceMarka = serviceMarka;
        }

        // GET: CarsController
        public async Task<IActionResult> IndexAsync()  
        {
            var model= await _service.GetAllAsync();
            return View(model);
        }

        // GET: CarsController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CarsController/Create
        public async Task<ActionResult> CreateAsync()
        {
            ViewBag.MarkaID = new SelectList(await _serviceMarka.GetAllAsync(),"id","Adi"); 
           
            return View();
        }

        // GET: CarsController/Test
        public ActionResult Test()
        {
            return View();
        }

        // POST: CarsController/Create     //post ve get alır ve gönderir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public  async Task<ActionResult> Create(Arac arac)
        {
            // Debug: Log the incoming data
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    // Log validation errors
                }
                return View(arac);
            }
            
            try
            {
                await _service.AddAsync(arac);
                await _service.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Hata oluştu: " + ex.Message);
            
            }

            ViewBag.MarkaID = new SelectList(await _serviceMarka.GetAllAsync(), "id", "Adi");
            return View(arac);
        }

        // GET: CarsController/Edit/5
        public async Task<ActionResult> EditAsync(int id)
        {
            ViewBag.MarkaID = new SelectList(await _serviceMarka.GetAllAsync(), "id", "Adi");
            var model = await _service.GetAllAsync();
            return View(model);
        }

        // POST: CarsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditAsync(int id, Arac arac)
        {

            if (ModelState.IsValid)
            {

                try
                {
                     _service.Update(arac);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Hata oluştu");
                }


            }
            ViewBag.MarkaID = new SelectList(await _serviceMarka.GetAllAsync(), "id", "Adi");
            return View(arac);
        }

        // GET: CarsController/Delete/5
        public async Task<ActionResult> DeleteAsync(int id)
        {
            var model = await _service.FindAsync(id);
            return View(model);
        }

        // POST: CarsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteAsync(int id, Arac arac)
        {
            if (ModelState.IsValid)
            {

                try
                {
                    _service.Delete(arac);
                    await _service.SaveAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("", "Hata oluştu");
                }

            }
            return View(arac);
        }
    }
}
