using System.Security.Claims;
using JobRadar.Data;
using JobRadar.Models;
using JobRadar.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobRadar.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private Task<UserProfile?> FindProfile() => _context.UserProfiles
            .Include(p => p.UserSkills)
            .FirstOrDefaultAsync(p => p.UserId == UserId);

        public async Task<IActionResult> Index()
        {
            var p = await FindProfile() ?? new UserProfile();
            await LoadSkills();

            return View(new ProfileViewModel
            {
                FirstName = p.FirstName,
                LastName = p.LastName,
                Headline = p.Headline,
                Summary = p.Summary,
                Education = p.Education,
                Experience = p.Experience,
                Certifications = p.Certifications,
                PreferredLocation = p.PreferredLocation,
                PreferredContractType = p.PreferredContractType,
                ExperienceLevel = p.ExperienceLevel,
                SkillIds = p.UserSkills.Select(s => s.SkillId).ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSkills();
                return View(model);
            }

            var p = await FindProfile();

            if (p == null)
            {
                p = new UserProfile { UserId = UserId };
                _context.UserProfiles.Add(p);
            }

            p.FirstName = model.FirstName;
            p.LastName = model.LastName;
            p.Headline = model.Headline;
            p.Summary = model.Summary;
            p.Education = model.Education;
            p.Experience = model.Experience;
            p.Certifications = model.Certifications;
            p.PreferredLocation = model.PreferredLocation;
            p.PreferredContractType = model.PreferredContractType;
            p.ExperienceLevel = model.ExperienceLevel;

            var selected = await _context.Skills
                .Where(s => model.SkillIds.Contains(s.Id))
                .Select(s => s.Id)
                .ToListAsync();

            foreach (var old in p.UserSkills.Where(s => !selected.Contains(s.SkillId)).ToList())
                p.UserSkills.Remove(old);

            foreach (var id in selected.Where(id => p.UserSkills.All(s => s.SkillId != id)))
                p.UserSkills.Add(new UserSkill { SkillId = id });

            await _context.SaveChangesAsync();

            TempData["Message"] = "Profil enregistré.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSkills()
        {
            ViewBag.Skills = await _context.Skills.OrderBy(s => s.Name).ToListAsync();
        }
    }
}