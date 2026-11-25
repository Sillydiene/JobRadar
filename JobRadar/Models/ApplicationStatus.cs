using System.ComponentModel.DataAnnotations;

namespace JobRadar.Models
{
    public enum ApplicationStatus
    {
        [Display(Name = "À examiner")]
        AExaminer = 0,

        [Display(Name = "À postuler")]
        APostuler = 1,

        [Display(Name = "Candidature envoyée")]
        CandidatureEnvoyee = 2,

        [Display(Name = "Entretien prévu")]
        EntretienPrevu = 3,

        [Display(Name = "En attente")]
        EnAttente = 4,

        [Display(Name = "Acceptée")]
        Acceptee = 5,

        [Display(Name = "Refusée")]
        Refusee = 6
    }
}
