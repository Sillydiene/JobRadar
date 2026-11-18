using JobRadar.Models;

namespace JobRadar.Data
{
    // Données fictives pour tester l'application (aucune vraie entreprise)
    public static class DemoData
    {
        public static JobSource[] Sources => new[]
        {
            new JobSource { Id = 1, Name = "Guichet-Emplois", BaseUrl = "https://exemple.com/guichet", IsActive = true },
            new JobSource { Id = 2, Name = "Site entreprise", BaseUrl = "https://exemple.com/carrieres", IsActive = true },
            new JobSource { Id = 3, Name = "Portail spécialisé", BaseUrl = "https://exemple.com/tech", IsActive = true }
        };

        public static Skill[] Skills => new[]
        {
            new Skill { Id = 1, Name = "C#" },
            new Skill { Id = 2, Name = "ASP.NET Core" },
            new Skill { Id = 3, Name = "SQL" },
            new Skill { Id = 4, Name = "JavaScript" },
            new Skill { Id = 5, Name = "Git" },
            new Skill { Id = 6, Name = "HTML/CSS" },
            new Skill { Id = 7, Name = "Entity Framework" },
            new Skill { Id = 8, Name = "Python" },
            new Skill { Id = 9, Name = "Azure" },
            new Skill { Id = 10, Name = "React" }
        };

        public static JobOffer[] Offers => new[]
        {
            new JobOffer { Id = 1, Title = "Développeur C# junior", CompanyName = "TechNova", Description = "Rejoignez notre équipe pour développer des applications web en C# et ASP.NET Core.", Location = "Montréal", ContractType = "Temps plein", Salary = 62000m, PublishedDate = new DateTime(2026, 11, 10), Deadline = new DateTime(2026, 12, 10), OriginalUrl = "https://exemple.com/offres/1", JobSourceId = 1 },
            new JobOffer { Id = 2, Title = "Développeur web full stack", CompanyName = "WebAtelier", Description = "Conception de sites web complets, du serveur à l'interface.", Location = "Québec", ContractType = "CDI", Salary = 72000m, PublishedDate = new DateTime(2026, 11, 12), OriginalUrl = "https://exemple.com/offres/2", JobSourceId = 2 },
            new JobOffer { Id = 3, Title = "Stagiaire en développement .NET", CompanyName = "CloudBec", Description = "Stage de fin d'études avec encadrement par une équipe expérimentée.", Location = "Sherbrooke", ContractType = "Stage", PublishedDate = new DateTime(2026, 11, 8), Deadline = new DateTime(2026, 12, 1), OriginalUrl = "https://exemple.com/offres/3", JobSourceId = 1 },
            new JobOffer { Id = 4, Title = "Analyste de données", CompanyName = "DataPulse", Description = "Analyse de grands jeux de données et production de rapports.", Location = "Laval", ContractType = "Temps plein", Salary = 68000m, PublishedDate = new DateTime(2026, 11, 14), OriginalUrl = "https://exemple.com/offres/4", JobSourceId = 3 },
            new JobOffer { Id = 5, Title = "Développeur front-end", CompanyName = "Pixel Studio", Description = "Création d'interfaces modernes et responsives.", Location = "Montréal", ContractType = "Contrat", Salary = 55000m, PublishedDate = new DateTime(2026, 11, 5), Deadline = new DateTime(2026, 11, 30), OriginalUrl = "https://exemple.com/offres/5", JobSourceId = 2 },
            new JobOffer { Id = 6, Title = "Administrateur de base de données", CompanyName = "TechNova", Description = "Gestion, optimisation et sauvegarde de bases SQL Server.", Location = "Gatineau", ContractType = "CDI", Salary = 78000m, PublishedDate = new DateTime(2026, 11, 11), OriginalUrl = "https://exemple.com/offres/6", JobSourceId = 3 },
            new JobOffer { Id = 7, Title = "Développeur Python", CompanyName = "DataPulse", Description = "Scripts d'automatisation et traitement de données.", Location = "Québec", ContractType = "Temps partiel", PublishedDate = new DateTime(2026, 11, 13), OriginalUrl = "https://exemple.com/offres/7", JobSourceId = 1 },
            new JobOffer { Id = 8, Title = "Développeur ASP.NET Core intermédiaire", CompanyName = "CloudBec", Description = "Développement d'API et d'applications MVC hébergées sur Azure.", Location = "Montréal", ContractType = "CDI", Salary = 85000m, PublishedDate = new DateTime(2026, 11, 15), OriginalUrl = "https://exemple.com/offres/8", JobSourceId = 2 }
        };

        public static JobOfferSkill[] OfferSkills => new[]
        {
            new JobOfferSkill { JobOfferId = 1, SkillId = 1 }, new JobOfferSkill { JobOfferId = 1, SkillId = 2 },
            new JobOfferSkill { JobOfferId = 1, SkillId = 3 }, new JobOfferSkill { JobOfferId = 1, SkillId = 5 },
            new JobOfferSkill { JobOfferId = 2, SkillId = 2 }, new JobOfferSkill { JobOfferId = 2, SkillId = 4 },
            new JobOfferSkill { JobOfferId = 2, SkillId = 6 }, new JobOfferSkill { JobOfferId = 2, SkillId = 10 },
            new JobOfferSkill { JobOfferId = 3, SkillId = 1 }, new JobOfferSkill { JobOfferId = 3, SkillId = 2 },
            new JobOfferSkill { JobOfferId = 3, SkillId = 7 },
            new JobOfferSkill { JobOfferId = 4, SkillId = 3 }, new JobOfferSkill { JobOfferId = 4, SkillId = 8 },
            new JobOfferSkill { JobOfferId = 5, SkillId = 4 }, new JobOfferSkill { JobOfferId = 5, SkillId = 6 },
            new JobOfferSkill { JobOfferId = 5, SkillId = 10 },
            new JobOfferSkill { JobOfferId = 6, SkillId = 3 }, new JobOfferSkill { JobOfferId = 6, SkillId = 9 },
            new JobOfferSkill { JobOfferId = 7, SkillId = 5 }, new JobOfferSkill { JobOfferId = 7, SkillId = 8 },
            new JobOfferSkill { JobOfferId = 8, SkillId = 1 }, new JobOfferSkill { JobOfferId = 8, SkillId = 2 },
            new JobOfferSkill { JobOfferId = 8, SkillId = 3 }, new JobOfferSkill { JobOfferId = 8, SkillId = 7 },
            new JobOfferSkill { JobOfferId = 8, SkillId = 9 }
        };
    }
}