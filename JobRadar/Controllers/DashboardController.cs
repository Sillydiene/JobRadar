using System.Security.Claims;
using System.Text.Json;
using JobRadar.Data;
using JobRadar.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


namespace JobRadar.Controllers
{

    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const string ViewedOffersSessionKey = "ViewedOffers";

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Compter les favoris de l'utilisateur connecté
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var viewModel = new DashboardViewModel
            {
                ViewedOffersCount = GetViewedIds().Count,
                FavoriteOffersCount = await _context.Favorites
                    .CountAsync(f => f.UserId == userId)
            };

            return View(viewModel);
        }

        public async Task<IActionResult> ViewedOffers()
        {
            var viewedIds = GetViewedIds();

            var offers = await _context.JobOffers
                .Where(j => viewedIds.Contains(j.Id))
                .ToListAsync();

            var viewModel = new ViewedOffersViewModel
            {
                Offers = offers
            };

            return View(viewModel);
        }

        // Lire les offres consultées dans la session
        private List<int> GetViewedIds()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var json = HttpContext.Session.GetString($"{ViewedOffersSessionKey}_{userId}");

            return string.IsNullOrEmpty(json)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
        }
    }
}