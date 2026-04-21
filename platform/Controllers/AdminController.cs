using Microsoft.AspNetCore.Mvc;

namespace platform.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
