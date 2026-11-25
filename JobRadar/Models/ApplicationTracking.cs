using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace JobRadar.Models
{
    public class ApplicationTracking
    {
        public int Id { get; set; }

       
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        
        public int JobOfferId { get; set; }
        public JobOffer? JobOffer { get; set; }

        public ApplicationStatus Status { get; set; } = ApplicationStatus.AExaminer;

      
        public DateTime? ApplicationDate { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}