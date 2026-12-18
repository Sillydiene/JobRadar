using System.Security.Claims;
using System.Text.Json;
using JobRadar.Data;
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
        public async Task<IActionResult> Index(
            string? keyword, string? location, string? contractType,
            decimal? minSalary, int? days, int? skillId)
        {
            var query = _context.JobOffers
                .Include(j => j.JobOfferSkills)
                .ThenInclude(js => js.Skill)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();

                query = query.Where(j =>
                    EF.Functions.Collate(j.Title, "Latin1_General_CI_AI").Contains(keyword) ||
                    EF.Functions.Collate(j.CompanyName, "Latin1_General_CI_AI").Contains(keyword) ||
                    EF.Functions.Collate(j.Description, "Latin1_General_CI_AI").Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                location = location.Trim();

                query = query.Where(j =>
                    j.Location != null &&
                    EF.Functions.Collate(j.Location, "Latin1_General_CI_AI").Contains(location));
            }

            if (!string.IsNullOrWhiteSpace(contractType))
                query = query.Where(j => j.ContractType == contractType);

            if (minSalary.HasValue)
                query = query.Where(j => j.Salary >= minSalary);

            if (days is > 0 and <= 365)
            {
                var since = DateTime.Today.AddDays(-days.Value);
                query = query.Where(j => j.PublishedDate >= since);
            }

            if (skillId.HasValue)
                query = query.Where(j => j.JobOfferSkills.Any(s => s.SkillId == skillId));

            // Remplir les listes déroulantes
            ViewBag.ContractTypes = await _context.JobOffers
                .Where(j => j.ContractType != null)
                .Select(j => j.ContractType!)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.Skills = await _context.Skills
                .OrderBy(s => s.Name)
                .ToListAsync();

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
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId != null)
            {
                var key = $"ViewedOffers_{userId}";
                var json = HttpContext.Session.GetString(key);

                var viewedIds = string.IsNullOrEmpty(json)
                    ? new List<int>()
                    : JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();

                if (!viewedIds.Contains(id))
                {
                    viewedIds.Add(id);
                    HttpContext.Session.SetString(key, JsonSerializer.Serialize(viewedIds));
                }
            }

            return View(job);
        }
    }
}