using System.ComponentModel.DataAnnotations;

namespace JobRadar.Models
{
    public class Skill
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public ICollection<JobOfferSkill> JobOfferSkills { get; set; } = new List<JobOfferSkill>();
    }
}