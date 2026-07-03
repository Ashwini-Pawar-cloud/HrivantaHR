using Microsoft.AspNetCore.Mvc;

namespace HrivantaHR.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}