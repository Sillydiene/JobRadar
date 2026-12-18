# JobRadar

Application web de recherche d'offres d'emploi développée avec ASP.NET Core MVC, Entity Framework Core et SQL Server. Projet du cours 420-DW4-AS, Collège LaSalle.

## Fonctionnalités

- **Offres** : liste avec recherche par mot-clé (titre, entreprise, description) et filtres par ville, type de contrat, salaire minimum, date de publication et compétence.
- **Détail d'une offre** : description, compétences demandées et lien vers l'annonce d'origine.
- **Comptes utilisateurs** : inscription, connexion et déconnexion avec ASP.NET Core Identity.
- **Favoris** : ajouter, retirer et consulter ses offres favorites, enregistrées dans la base de données.
- **Candidatures** : suivi par offre avec statut, date de candidature et notes personnelles.
- **Profil professionnel** : identité, formations, expériences, certifications, préférences de recherche et compétences.
- **Tableau de bord** : nombre d'offres consultées et d'offres favorites, avec la liste des offres consultées.
- **Données de démonstration** pour tester l'application.

## Limites connues

- Les offres sont des données fictives : il n'y a pas encore d'importation automatique depuis des sites d'emploi.
- Les offres consultées sont conservées dans la session et sont perdues à son expiration.
- Les statuts des candidatures sont mis à jour manuellement par l'utilisateur.

## Technologies

- C# et .NET 9
- ASP.NET Core MVC
- Entity Framework Core avec SQL Server (LocalDB)
- ASP.NET Core Identity
- Bootstrap 5, Font Awesome

## Lancer le projet

1. Ouvrir `JobRadar.slnx` dans Visual Studio.
2. Créer la base de données avec les migrations : `dotnet ef database update`
3. Optionnel, pour créer un compte administrateur, définir ses identifiants dans les secrets de l'utilisateur :
   `dotnet user-secrets set "AdminAccount:Email" "votre@courriel.com"`
   `dotnet user-secrets set "AdminAccount:Password" "votre-mot-de-passe"`
4. Lancer le projet avec F5.

## Équipe

- Wilfried Tamba Soh : base de données, authentification, profil, candidatures et favoris.
- El Hadji : interface, pages et expérience utilisateur.

## Auteur

Wilfried alan Tamba Soh, El Hadji Silly Diène , étudiant en développement web au Collège LaSalle.
