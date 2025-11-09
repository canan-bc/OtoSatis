using Microsoft.AspNetCore.Mvc;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{

    [Area("Admin")] // sılaş admin yapmayı unutma

    public class MainController : Controller
    {
        public IActionResult Index()
        {
            return View();

        }
    }
}
