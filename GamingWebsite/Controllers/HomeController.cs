using Microsoft.AspNetCore.Mvc;

namespace GamingWebsite.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AboutMe()
        {
            return View();
        }

        public IActionResult AboutOverwatch()
        {
            return View();
        }
    }
}