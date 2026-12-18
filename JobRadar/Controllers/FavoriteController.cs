using System.Security.Claims;
using JobRadar.Data;
using JobRadar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobRadar.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoriteController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var jobs = await _context.JobOffers
                .Include(j => j.JobOfferSkills)
                .ThenInclude(js => js.Skill)
                .Where(j => _context.Favorites.Any(f =>
                    f.UserId == UserId && f.JobOfferId == j.Id))
                .ToListAsync();

            return View(jobs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id)
        {
            if (!await _context.JobOffers.AnyAsync(j => j.Id == id))
                return NotFound();

            var exists = await _context.Favorites
                .AnyAsync(f => f.UserId == UserId && f.JobOfferId == id);

            if (!exists)
            {
                _context.Favorites.Add(new Favorite { UserId = UserId, JobOfferId = id });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Retour après la connexion : on revient à la page de l'offre
        [HttpGet, ActionName("Add")]
        public IActionResult AddAfterLogin(int id)
        {
            return RedirectToAction("Details", "Job", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == UserId && f.JobOfferId == id);

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}