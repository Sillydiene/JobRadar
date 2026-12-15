using JobRadar.Data;
using JobRadar.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace JobRadar.Controllers
{
    public class JobController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Afficher les offres selon les critères de recherche
        public async Task<IActionResult> Index(string? keyword, string? location)
        {
            var query = _context.JobOffers
                .Include(j => j.JobOfferSkills)
                .ThenInclude(js => js.Skill)
                .AsQueryable();

            // Filtrer par mot-clé : titre, entreprise ou description
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(j =>
                    EF.Functions.Collate(j.Title, "Latin1_General_CI_AI").Contains(keyword) ||
                    EF.Functions.Collate(j.CompanyName, "Latin1_General_CI_AI").Contains(keyword) ||
                    EF.Functions.Collate(j.Description, "Latin1_General_CI_AI").Contains(keyword));
            }

            // Filtrer par ville
            if (!string.IsNullOrWhiteSpace(location))
            {
                location = location.Trim();

                query = query.Where(j =>
                    j.Location != null &&
                    EF.Functions.Collate(j.Location, "Latin1_General_CI_AI").Contains(location));
            }

            var jobs = await query
                .OrderByDescending(j => j.PublishedDate)
                .ToListAsync();

            return View(jobs);
        }

        // Afficher le détail d'une offre
        public async Task<IActionResult> Details(int id)
        {
            var job = await _context.JobOffers
                .Include(j => j.JobOfferSkills)
                .ThenInclude(js => js.Skill)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
            {
                return NotFound();
            }

            // Enregistrer l'offre comme consultée
            const string viewedSessionKey = "ViewedOffers";

            var viewedJson = HttpContext.Session.GetString(viewedSessionKey);

            var viewedIds = string.IsNullOrEmpty(viewedJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(viewedJson)
                    ?? new List<int>();

            if (!viewedIds.Contains(id))
            {
                viewedIds.Add(id);

                HttpContext.Session.SetString(
                    viewedSessionKey,
                    JsonSerializer.Serialize(viewedIds));
            }

            return View(job);
        }
    }
}