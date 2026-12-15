# JobRadar

Application web de recherche d'offres d'emploi développée avec ASP.NET Core MVC, Entity Framework Core et SQL Server. Projet du cours 420-DW4-AS, Collège LaSalle.

## Fonctionnalités

- Liste des offres avec recherche par mot-clé (titre, entreprise, description) et filtre par ville.
- Page de détail d'une offre.
- Favoris : ajouter, retirer et consulter ses offres favorites.
- Comptes utilisateurs avec ASP.NET Core Identity.
- Données de démonstration pour tester l'application.

## En cours de développement

- Profil professionnel et compétences.
- Suivi des candidatures et tableau de bord.

## Technologies

- C# et .NET 9
- ASP.NET Core MVC
- Entity Framework Core avec SQL Server (LocalDB)
- ASP.NET Core Identity

## Lancer le projet

1. Ouvrir la solution dans Visual Studio.
2. Créer la base de données avec les migrations : dotnet ef database update
3. Optionnel, pour créer un compte administrateur, définir ses identifiants dans les secrets de l'utilisateur :
   dotnet user-secrets set "AdminAccount:Email" "votre@courriel.com"
   dotnet user-secrets set "AdminAccount:Password" "votre-mot-de-passe"
4. Lancer le projet avec F5.

## Auteur

Wilfried Tamba Soh, étudiant en développement web au Collège LaSalle.
