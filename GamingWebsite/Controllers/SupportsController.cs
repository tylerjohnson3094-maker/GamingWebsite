using Microsoft.AspNetCore.Mvc;

namespace GamingWebsite.Controllers
{
    public class SupportsController : Controller
    {
        public IActionResult Brigitte()
        {
            return View();
        }

        public IActionResult Ana()
        {
            return View();
        }
    }
}