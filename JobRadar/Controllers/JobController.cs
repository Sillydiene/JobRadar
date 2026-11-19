
using Microsoft.AspNetCore.Mvc;

namespace JobRadar.Controllers
{
    public class JobController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            ViewData["Id"] = id;
            return View();
        }
    }
}
