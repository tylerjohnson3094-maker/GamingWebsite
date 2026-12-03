using GamingWebsite.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamingWebsite.Controllers
{
    public class HeroesController : Controller
    {
        private readonly OverwatchContext _context;

        public HeroesController(OverwatchContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? role)
        {
            var query = _context.Heroes.AsQueryable();

            if (!string.IsNullOrEmpty(role))
            {
                query = query.Where(h => h.Role == role);
            }

            ViewData["SelectedRole"] = role;

            var heroes = await query
                .OrderBy(h => h.Role)
                .ThenBy(h => h.Name)
                .ToListAsync();

            return View(heroes);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hero = await _context.Heroes.FirstOrDefaultAsync(h => h.Id == id);

            if (hero == null)
            {
                return NotFound();
            }

            return View(hero);
        }
    }
}