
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

        // Afficher toutes les offres
        public async Task<IActionResult> Index()
        {
            var jobs = await _context.JobOffers
                .Include(j => j.JobOfferSkills)
                .ThenInclude(js => js.Skill)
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
