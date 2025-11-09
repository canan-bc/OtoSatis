using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OtoServisSatis.WebUI.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize] // Login olmadan erişilemez
    public class MainController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
