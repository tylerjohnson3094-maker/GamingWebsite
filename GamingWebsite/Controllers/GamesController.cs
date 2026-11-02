using Microsoft.AspNetCore.Mvc;

namespace GamingWebsite.Controllers
{
    public class GamesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Favorites()
        {
            return View();
        }
    }
}