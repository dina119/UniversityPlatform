using Microsoft.AspNetCore.Mvc;

namespace platform.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
