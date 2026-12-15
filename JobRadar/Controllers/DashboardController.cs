using JobRadar.Data;
using JobRadar.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace JobRadar.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const string FavoritesSessionKey = "Favorites";
        private const string ViewedOffersSessionKey = "ViewedOffers";

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Récupérer les offres consultées
            var viewedJson = HttpContext.Session.GetString(ViewedOffersSessionKey);

            var viewedIds = string.IsNullOrEmpty(viewedJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(viewedJson)
                    ?? new List<int>();

            // Récupérer les favoris
            var favoritesJson = HttpContext.Session.GetString(FavoritesSessionKey);

            var favoriteIds = string.IsNullOrEmpty(favoritesJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(favoritesJson)
                    ?? new List<int>();

            var viewModel = new DashboardViewModel
            {
                ViewedOffersCount = viewedIds.Count,
                FavoriteOffersCount = favoriteIds.Count
            };

            return View(viewModel);
        }
        public async Task<IActionResult> ViewedOffers()
        {
            const string ViewedOffersSessionKey = "ViewedOffers";

            var viewedJson = HttpContext.Session.GetString(ViewedOffersSessionKey);

            var viewedIds = string.IsNullOrEmpty(viewedJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(viewedJson)
                    ?? new List<int>();

            var offers = await _context.JobOffers
                .Where(j => viewedIds.Contains(j.Id))
                .ToListAsync();

            var viewModel = new ViewedOffersViewModel
            {
                Offers = offers
            };

            return View(viewModel);
        }
    }
}