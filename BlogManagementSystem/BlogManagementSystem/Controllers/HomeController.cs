using Microsoft.AspNetCore.Mvc;

namespace BlogManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
