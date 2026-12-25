# Personalized Learning Platform

A database-driven educational web application that helps learners discover suitable learning tracks, enroll in courses, access learning materials, take quizzes, and monitor their progress.

Developed as a team graduation project at Modern University for Technology and Information (MTI), completed in June 2025.

## Features

| Area | Functionality |
| --- | --- |
| Learning tracks | Explore tracks and the courses associated with each track. |
| Course management | Create and maintain courses, learning materials, quizzes, and project ideas. |
| Enrollment | Students can enroll in courses and access their enrolled courses. |
| Progress tracking | Track completed learning materials and calculate course progress. |
| Quizzes | Take multiple-choice quizzes, receive scores, and view submitted answers. |
| Recommendations | Suggest a learning track based on skills and show associated courses through a separate recommendation component. |
| User management | ASP.NET Core Identity authentication and role-based features for students, instructors, and administrators. |
| Dashboards | Role-specific dashboards for learners, instructors, and administrators. |

## Technology stack

- **Backend:** C#, .NET 8, ASP.NET Core MVC, ASP.NET Core Identity
- **Data access:** Entity Framework Core 8, generic and specialized repositories
- **Database:** Microsoft SQL Server, EF Core migrations and Fluent API
- **Frontend:** Razor views, HTML, CSS, Bootstrap and JavaScript
- **Recommendation component:** Python model scripts and artifacts, tracked using Git LFS
- **Version control:** Git and GitHub

## Architecture

The web application follows an MVC structure with a repository-based data access layer. ASP.NET Core's built-in dependency injection registers the repositories and database context.

```mermaid
flowchart TD
    A[Browser / Razor UI] --> B[MVC Controllers]
    B --> C[Repository Interfaces]
    C --> D[Generic and Specialized Repositories]
    D --> E[EF Core ApplicationDBContext]
    E --> F[(SQL Server)]
    B --> G[ASP.NET Core Identity]
    G --> E
    B --> H[Recommendation Service]
```

### Database design

The data model includes users, courses, tracks, enrollments, learning materials, quizzes, questions, quiz results, projects, recommendations, and completion records. Explicit association entities connect courses to tracks and learning materials; enrollment links students to courses, and completed material records track progress per enrollment.

Key relationships include:

- **Course ↔ Track:** many-to-many through `CourseTrack`.
- **Student ↔ Course:** many-to-many through `Enrollment`.
- **Course ↔ Learning Material:** many-to-many through `CourseMaterial`.
- **Quiz → Question:** one-to-many.
- **Enrollment → CompletedMaterial:** one-to-many.

See [ApplicationDBContext.cs](Graduation%20Project/Data/ApplicationDBContext.cs) for the full EF Core configuration.

## Repository structure

```text
Graduation-Project/
├── Graduation Project.sln
├── Graduation Project/
│   ├── Controllers/          # MVC request handling
│   ├── Data/                 # EF Core context and migrations
│   ├── Models/               # Domain entities and Identity user
│   ├── Repositories/         # Generic and entity-specific data access
│   │   └── Interfaces/
│   ├── ViewModels/           # UI-specific models
│   ├── Views/                # Razor views and layouts
│   ├── wwwroot/              # Static web assets
│   ├── Program.cs            # DI and middleware configuration
│   └── Graduation Project.csproj
└── model interact/           # Separate recommendation model assets
```

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (SQL Server Express or LocalDB is suitable for local Windows development)
- Git and [Git LFS](https://git-lfs.com/) if you need the model artifacts
- Visual Studio 2022 with ASP.NET and web development workload, or a compatible IDE (optional)

### 1. Clone and restore

```bash
git clone https://github.com/a7medroshdy/Graduation-Project.git
cd Graduation-Project
dotnet restore "Graduation Project.sln"
```

To download large model assets when needed, install and initialize Git LFS and run `git lfs pull`.

### 2. Configure a local database

The application reads `ConnectionStrings:DefaultConnection` from its configuration. Override it locally rather than committing database credentials. For example, in PowerShell on Windows with LocalDB:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\MSSQLLocalDB;Database=PersonalizedLearning;Trusted_Connection=True;TrustServerCertificate=True;'
```

For a different SQL Server instance, use the appropriate local connection string.

### 3. Apply the EF Core migration

Install an EF Core 8 CLI tool if you do not already have one:

```bash
dotnet tool install --global dotnet-ef --version 8.0.0
dotnet ef database update --project "Graduation Project/Graduation Project.csproj" --startup-project "Graduation Project/Graduation Project.csproj"
```

A fresh database needs the `Student`, `Instructor`, and `Admin` Identity roles provisioned before using the role-based features. The migration creates the schema, but the current startup code does not automatically seed these roles. Use local development-only role seeding or a verified demo database. Do not import personal user data or real credentials into a demo environment.

### 4. Run the MVC application

```bash
dotnet run --project "Graduation Project/Graduation Project.csproj"
```

Open the local URL printed in the terminal. The learning-track recommendation feature requires a running, compatible recommendation service; its model assets are maintained separately and the MVC controller currently references a service URL. The setup above documents the main MVC application; it has not been validated against a fresh database in this documentation pass.

## My contributions — Ahmed Roshdy

As the primary developer responsible for the .NET backend and database infrastructure, my contributions included:

- Designing the relational schema and configuring entity relationships with EF Core.
- Developing the main MVC controllers for course and track management, enrollment, learning materials, and student progress.
- Implementing authentication and role-based authorization using ASP.NET Core Identity.
- Building reusable generic and entity-specific repositories and registering them with dependency injection.
- Contributing to the integration of backend functionality with the Razor-based user interface.

The recommendation model was developed as a separate team contribution.

## Project status

Completed academic project (June 2025). This repository documents the implemented features and architecture; it is not presented as a production deployment. A fresh environment may require local role seeding and recommendation service configuration.

**Backend contributor:** [Ahmed Roshdy](https://github.com/a7medroshdy) — backend and database development, with the graduation project team.
