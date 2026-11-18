using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobRadar.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "JobSources",
                columns: new[] { "Id", "BaseUrl", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, "https://exemple.com/guichet", true, "Guichet-Emplois" },
                    { 2, "https://exemple.com/carrieres", true, "Site entreprise" },
                    { 3, "https://exemple.com/tech", true, "Portail spécialisé" }
                });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "C#" },
                    { 2, "ASP.NET Core" },
                    { 3, "SQL" },
                    { 4, "JavaScript" },
                    { 5, "Git" },
                    { 6, "HTML/CSS" },
                    { 7, "Entity Framework" },
                    { 8, "Python" },
                    { 9, "Azure" },
                    { 10, "React" }
                });

            migrationBuilder.InsertData(
                table: "JobOffers",
                columns: new[] { "Id", "CompanyName", "ContractType", "Deadline", "Description", "JobSourceId", "Location", "OriginalUrl", "PublishedDate", "Salary", "Title" },
                values: new object[,]
                {
                    { 1, "TechNova", "Temps plein", new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rejoignez notre équipe pour développer des applications web en C# et ASP.NET Core.", 1, "Montréal", "https://exemple.com/offres/1", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 62000m, "Développeur C# junior" },
                    { 2, "WebAtelier", "CDI", null, "Conception de sites web complets, du serveur à l'interface.", 2, "Québec", "https://exemple.com/offres/2", new DateTime(2026, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 72000m, "Développeur web full stack" },
                    { 3, "CloudBec", "Stage", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stage de fin d'études avec encadrement par une équipe expérimentée.", 1, "Sherbrooke", "https://exemple.com/offres/3", new DateTime(2026, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Stagiaire en développement .NET" },
                    { 4, "DataPulse", "Temps plein", null, "Analyse de grands jeux de données et production de rapports.", 3, "Laval", "https://exemple.com/offres/4", new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 68000m, "Analyste de données" },
                    { 5, "Pixel Studio", "Contrat", new DateTime(2026, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Création d'interfaces modernes et responsives.", 2, "Montréal", "https://exemple.com/offres/5", new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 55000m, "Développeur front-end" },
                    { 6, "TechNova", "CDI", null, "Gestion, optimisation et sauvegarde de bases SQL Server.", 3, "Gatineau", "https://exemple.com/offres/6", new DateTime(2026, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 78000m, "Administrateur de base de données" },
                    { 7, "DataPulse", "Temps partiel", null, "Scripts d'automatisation et traitement de données.", 1, "Québec", "https://exemple.com/offres/7", new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Développeur Python" },
                    { 8, "CloudBec", "CDI", null, "Développement d'API et d'applications MVC hébergées sur Azure.", 2, "Montréal", "https://exemple.com/offres/8", new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 85000m, "Développeur ASP.NET Core intermédiaire" }
                });

            migrationBuilder.InsertData(
                table: "JobOfferSkills",
                columns: new[] { "JobOfferId", "SkillId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 1, 5 },
                    { 2, 2 },
                    { 2, 4 },
                    { 2, 6 },
                    { 2, 10 },
                    { 3, 1 },
                    { 3, 2 },
                    { 3, 7 },
                    { 4, 3 },
                    { 4, 8 },
                    { 5, 4 },
                    { 5, 6 },
                    { 5, 10 },
                    { 6, 3 },
                    { 6, 9 },
                    { 7, 5 },
                    { 7, 8 },
                    { 8, 1 },
                    { 8, 2 },
                    { 8, 3 },
                    { 8, 7 },
                    { 8, 9 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 2, 4 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 2, 10 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 3, 7 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 4, 8 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 5, 6 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 5, 10 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 6, 9 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 7, 5 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 7, 8 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 8, 1 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 8, 2 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 8, 3 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 8, 7 });

            migrationBuilder.DeleteData(
                table: "JobOfferSkills",
                keyColumns: new[] { "JobOfferId", "SkillId" },
                keyValues: new object[] { 8, 9 });

            migrationBuilder.DeleteData(
                table: "JobOffers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "JobOffers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "JobOffers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "JobOffers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "JobOffers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "JobOffers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "JobOffers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "JobOffers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Skills",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "JobSources",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
