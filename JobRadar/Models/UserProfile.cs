using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace JobRadar.Models
{
    public class UserProfile
    {
        public int Id { get; set; }

        // Lien vers le compte Identity
        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [StringLength(150)]
        public string? Headline { get; set; }          // ex. : « Développeur web junior »

        [StringLength(2000)]
        public string? Summary { get; set; }

        [StringLength(2000)]
        public string? Education { get; set; }

        [StringLength(2000)]
        public string? Experience { get; set; }

        [StringLength(1000)]
        public string? Certifications { get; set; }

        // Préférences de recherche
        [StringLength(150)]
        public string? PreferredLocation { get; set; }

        [StringLength(50)]
        public string? PreferredContractType { get; set; }

        [StringLength(50)]
        public string? ExperienceLevel { get; set; }   // Débutant, Intermédiaire, Senior

        public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
    }
}