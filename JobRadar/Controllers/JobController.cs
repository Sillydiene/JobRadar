using JobRadar.Data;
using JobRadar.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

            return View(job);
        }
    }
}