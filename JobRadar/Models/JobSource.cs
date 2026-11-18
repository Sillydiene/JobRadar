using System.ComponentModel.DataAnnotations;

namespace JobRadar.Models
{
    public class JobSource
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        public string? BaseUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();
    }
}