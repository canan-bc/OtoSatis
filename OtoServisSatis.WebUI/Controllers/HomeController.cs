using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtoServisSatis.Entities;
using OtoServisSatis.Service.Abstract;
using OtoServisSatis.WebUI.Areas.Admin.Controllers;
using OtoServisSatis.WebUI.Models;

namespace OtoServisSatis.WebUI.Controllers
{
    [AllowAnonymous] // Public sayfalar için login gerekmez
    //div class="carousel-indicators"> araştır
    public class HomeController : Controller
    {
        
        private readonly IService<Slider> _service;
        private readonly IService<Arac> _serviceArac;

        public HomeController(IService<Slider> service, IService<Arac> serviceArac)
        {
            _service = service;
            _serviceArac = serviceArac;
        }


        public async Task<IActionResult> Index()
        {
            var model = new HomePageViewModelcs
            {
                Sliders = await _service.GetAllAsync(),
                Araclar = await _serviceArac.GetAllAsync()
            };
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Route("AccessDenied")]
        public IActionResult AccessDenied()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
