using Microsoft.AspNetCore.Identity;

namespace JobRadar.Models
{
    public class Favorite
    {
        public int Id { get; set; }

       
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

       
        public int JobOfferId { get; set; }
        public JobOffer? JobOffer { get; set; }

        public DateTime SavedDate { get; set; } = DateTime.Now;
    }
}