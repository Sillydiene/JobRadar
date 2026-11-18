using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobRadar.Models
{
    public class JobOffer
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Location { get; set; }

        [StringLength(50)]
        public string? ContractType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Salary { get; set; }

        public DateTime PublishedDate { get; set; }

        public DateTime? Deadline { get; set; }

        [Required, StringLength(500)]
        public string OriginalUrl { get; set; } = string.Empty;

        // Lien vers la source (clé étrangère)
        public int JobSourceId { get; set; }
        public JobSource? JobSource { get; set; }
        public ICollection<JobOfferSkill> JobOfferSkills { get; set; } = new List<JobOfferSkill>();
    }
}