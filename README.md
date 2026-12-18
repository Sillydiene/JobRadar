# JobRadar – Job Search & Application Tracking Platform

<p align="center">
  <img src="https://img.shields.io/badge/ASP.NET_Core-9.0-512BD4?logo=dotnet&logoColor=white" alt="ASP.NET Core 9" />
  <img src="https://img.shields.io/badge/C%23-Backend-239120?logo=csharp&logoColor=white" alt="C Sharp" />
  <img src="https://img.shields.io/badge/SQL_Server-Database-CC2927?logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Entity_Framework_Core-ORM-512BD4" alt="Entity Framework Core" />
</p>

## Overview

**JobRadar** is a web-based job search and application tracking platform developed collaboratively using ASP.NET Core MVC and C#.

The platform brings job opportunities together in one interface and helps users search for positions, explore job details, manage favorites, track applications, and manage their professional profiles.

The project was developed as part of an academic software development project, with a focus on MVC architecture, database integration, authentication, and user interface design.

## Features

### 1. User Authentication
- User registration and login.
- Authentication and account management using ASP.NET Core Identity.
- Access to personal features for authenticated users.

### 2. Job Search and Filtering
- Search by job title, company, or description.
- Filter by location.
- Filter by contract type.
- Set a minimum salary.
- Filter by publication date.
- Filter by required technical skills.
- Display job offers ordered by publication date.

### 3. Job Details
- View detailed job descriptions.
- Display company, location, contract type, salary, and publication information.
- View required skills.
- Access the original job advertisement when available.

### 4. Favorites
- Add job offers to favorites.
- View saved job offers.
- Remove offers from favorites.

### 5. Application Tracking
- Record job offers for which the user intends to apply.
- View tracked applications.
- Manage application status.

### 6. Professional Profile
- Manage personal information.
- Add a professional headline and summary.
- Record education and experience.
- Add certifications.
- Select professional skills and preferences.

### 7. Dashboard
- View the number of job offers consulted.
- View the number of favorite offers.
- Access previously consulted job offers.

## Screenshots

### Home Page

![JobRadar Home Page](screenshot-Jobradar/home.png)

### Job Search

![Job Search](screenshot-Jobradar/search.png)

### Search and Filters

![Job Search Filters](screenshot-Jobradar/search%282%29.png)

### Job Details

![Job Offer Details](screenshot-Jobradar/jobOffer.png)

### Favorites

![Favorite Job Offers](screenshot-Jobradar/favorite.png)

### Dashboard

![JobRadar Dashboard](screenshot-Jobradar/dashboard.png)

### Viewed Job Offers

![Viewed Job Offers](screenshot-Jobradar/offre-consulte.png)

### Login

![Login Page](screenshot-Jobradar/login.png)

## Technology Stack

| Category | Technologies |
|---|---|
| Backend | C#, ASP.NET Core MVC 9 |
| Frontend | Razor Views, HTML, CSS, JavaScript |
| UI Framework | Bootstrap |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Icons | Font Awesome |
| Version Control | Git and GitHub |

## Architecture

The application follows the **Model-View-Controller (MVC)** architectural pattern.

```text
JobRadar/
│
├── Controllers/
│   ├── ApplicationController.cs
│   ├── DashboardController.cs
│   ├── FavoriteController.cs
│   ├── JobController.cs
│   └── ProfileController.cs
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── Migrations/
│
├── Models/
│
├── ViewModels/
│
├── Views/
│   ├── Application/
│   ├── Dashboard/
│   ├── Favorite/
│   ├── Home/
│   ├── Job/
│   ├── Profile/
│   └── Shared/
│
└── wwwroot/
    ├── css/
    ├── js/
    └── lib/
```

## Getting Started

### Prerequisites

- Visual Studio 2022 or later.
- .NET 9 SDK.
- SQL Server LocalDB or a compatible SQL Server instance.
- Git.

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/sillydiene/JobRadar.git
cd JobRadar
```

**2. Open the solution**

Open `JobRadar.slnx` in Visual Studio.

**3. Configure the database**

Configure the `DefaultConnection` connection string in `JobRadar/appsettings.json` to point to your local SQL Server database.

Do not commit personal database passwords or sensitive credentials.

**4. Apply database migrations**

Open the Package Manager Console in Visual Studio and run:

```powershell
Update-Database
```

**5. Run the application**

Press `F5` in Visual Studio or run:

```bash
dotnet run
```

## Current Limitations and Future Improvements

The project is still evolving. Some features remain to be implemented.

**Real-time job offer aggregation is not yet implemented.**

Currently, the application does not automatically retrieve and synchronize new job offers in real time from external job platforms.

Potential future improvements include:

- Integrating external job APIs and authorized data sources.
- Automating job offer collection and synchronization.
- Expanding search and filtering capabilities.
- Improving application tracking and dashboard analytics.
- Enhancing the user experience.

## Collaboration

This project was developed collaboratively.

**Collaborators:**

- **Silly Diene** – [GitHub: sillydiene](https://github.com/sillydiene)
- **Wilfried Tamba Soh** – [GitHub: Tamba2004](https://github.com/Tamba2004)

The project involved collaborative development across the application interface, database integration, search functionality, authentication, and user-oriented features.

## Project Status

**Status:** Ongoing development.

The main application features are implemented, while real-time job offer aggregation remains a planned improvement.

---

<p align="center">
  Developed with ASP.NET Core MVC and C#.
</p>