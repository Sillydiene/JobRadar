using JobRadar.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace JobRadar.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<JobSource> JobSources { get; set; }
        public DbSet<JobOffer> JobOffers { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<JobOfferSkill> JobOfferSkills { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<UserSkill> UserSkills { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Clé composée de la table de liaison
            modelBuilder.Entity<JobOfferSkill>()
                .HasKey(jos => new { jos.JobOfferId, jos.SkillId });

            modelBuilder.Entity<JobSource>().HasData(DemoData.Sources);
            modelBuilder.Entity<Skill>().HasData(DemoData.Skills);
            modelBuilder.Entity<JobOffer>().HasData(DemoData.Offers);
            modelBuilder.Entity<JobOfferSkill>().HasData(DemoData.OfferSkills);
            modelBuilder.Entity<UserSkill>().HasKey(us => new { us.UserProfileId, us.SkillId });
            modelBuilder.Entity<UserProfile>().HasIndex(p => p.UserId).IsUnique();
        }
    }
}