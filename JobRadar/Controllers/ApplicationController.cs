using System.Security.Claims;
using JobRadar.Data;
using JobRadar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobRadar.Controllers
{
    [Authorize]
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var applications = await _context.ApplicationTrackings
                .Include(a => a.JobOffer)
                .Where(a => a.UserId == UserId)
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();

            return View(applications);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int id)
        {
            if (!await _context.JobOffers.AnyAsync(j => j.Id == id))
                return NotFound();

            var exists = await _context.ApplicationTrackings
                .AnyAsync(a => a.UserId == UserId && a.JobOfferId == id);

            if (!exists)
            {
                _context.ApplicationTrackings.Add(new ApplicationTracking
                {
                    UserId = UserId,
                    JobOfferId = id,
                    Status = ApplicationStatus.APostuler
                });
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Retour après la connexion : on revient à la page de l'offre
        [HttpGet, ActionName("Apply")]
        public IActionResult ApplyAfterLogin(int id)
        {
            return RedirectToAction("Details", "Job", new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
            int id, ApplicationStatus status, DateTime? applicationDate, string? notes)
        {
            var application = await _context.ApplicationTrackings
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == UserId);

            if (application == null)
                return NotFound();

            if (!ModelState.IsValid || !Enum.IsDefined(status) || notes?.Length > 2000)
            {
                TempData["Message"] = "Modification refusée : vérifiez les champs.";
                return RedirectToAction(nameof(Index));
            }

            application.Status = status;
            application.ApplicationDate = applicationDate
                ?? (status == ApplicationStatus.CandidatureEnvoyee ? DateTime.Today : null);
            application.Notes = notes;
            await _context.SaveChangesAsync();

            TempData["Message"] = "Candidature mise à jour.";
            return RedirectToAction(nameof(Index));
        }
    }
}