using JobRadar.Data;
using JobRadar.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace JobRadar.Controllers
{
    public class FavoriteController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string FavoritesSessionKey = "Favorites";

        public FavoriteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Afficher les offres favorites
        public async Task<IActionResult> Index()
        {
            var favoritesJson = HttpContext.Session.GetString(FavoritesSessionKey);

            var favoriteIds = string.IsNullOrEmpty(favoritesJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(favoritesJson) ?? new List<int>();

            var jobs = await _context.JobOffers
                .Include(j => j.JobOfferSkills)
                .ThenInclude(js => js.Skill)
                .Where(j => favoriteIds.Contains(j.Id))
                .ToListAsync();

            return View(jobs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int id)
        {
            var favoritesJson = HttpContext.Session.GetString(FavoritesSessionKey);

            var favoriteIds = string.IsNullOrEmpty(favoritesJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(favoritesJson) ?? new List<int>();

            if (!favoriteIds.Contains(id))
            {
                favoriteIds.Add(id);
            }

            HttpContext.Session.SetString(
                FavoritesSessionKey,
                JsonSerializer.Serialize(favoriteIds));

            return RedirectToAction("Index", "Favorite");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var favoritesJson = HttpContext.Session.GetString(FavoritesSessionKey);

            var favoriteIds = string.IsNullOrEmpty(favoritesJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(favoritesJson) ?? new List<int>();

            favoriteIds.Remove(id);

            HttpContext.Session.SetString(
                FavoritesSessionKey,
                JsonSerializer.Serialize(favoriteIds));

            return RedirectToAction(nameof(Index));
        }
    }
}