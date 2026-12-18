using System.ComponentModel.DataAnnotations;

namespace JobRadar.ViewModels
{
    public class ProfileViewModel
    {
        [Display(Name = "Prénom"), StringLength(100)]
        public string? FirstName { get; set; }

        [Display(Name = "Nom"), StringLength(100)]
        public string? LastName { get; set; }

        [Display(Name = "Titre professionnel"), StringLength(150)]
        public string? Headline { get; set; }

        [Display(Name = "Présentation"), StringLength(2000), DataType(DataType.MultilineText)]
        public string? Summary { get; set; }

        [Display(Name = "Formations"), StringLength(2000), DataType(DataType.MultilineText)]
        public string? Education { get; set; }

        [Display(Name = "Expériences"), StringLength(2000), DataType(DataType.MultilineText)]
        public string? Experience { get; set; }

        [Display(Name = "Certifications"), StringLength(1000), DataType(DataType.MultilineText)]
        public string? Certifications { get; set; }

        [Display(Name = "Ville souhaitée"), StringLength(150)]
        public string? PreferredLocation { get; set; }

        [Display(Name = "Contrat souhaité"), StringLength(50)]
        public string? PreferredContractType { get; set; }

        [Display(Name = "Niveau d'expérience"), StringLength(50)]
        public string? ExperienceLevel { get; set; }

        public List<int> SkillIds { get; set; } = new();
    }
}