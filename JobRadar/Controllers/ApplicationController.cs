
using JobRadar.Data;
using JobRadar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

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

        // Enregistrer une intention de candidature
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int id)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            // Vérifier que l'offre existe
            var jobExists = await _context.JobOffers
                .AnyAsync(j => j.Id == id);

            if (!jobExists)
                return NotFound();

            // Vérifier si l'utilisateur a déjà sélectionné cette offre
            var alreadyApplied = await _context.ApplicationTrackings
                .AnyAsync(a =>
                    a.UserId == userId &&
                    a.JobOfferId == id);

            if (!alreadyApplied)
            {
                var application = new ApplicationTracking
                {
                    UserId = userId!,
                    JobOfferId = id,
                    Status = ApplicationStatus.APostuler,
                    CreatedDate = DateTime.Now
                };

                _context.ApplicationTrackings.Add(application);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(
                "Details", "Job", new { id });
        }
    }
}
