using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    public class DashboardController : Controller
    {
        public DashboardController()
        {
        }   
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
    }
}
