namespace JobRadar.Models
{
    public class UserSkill
    {
        public int UserProfileId { get; set; }
        public UserProfile? UserProfile { get; set; }

        public int SkillId { get; set; }
        public Skill? Skill { get; set; }

        // Niveau de maîtrise de 1 (débutant) à 5 (expert)
        public int Level { get; set; } = 1;
    }
}