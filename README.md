# Dashboard

ASP.NET Core MVC dashboard application for power-system operations and training modules (AGC, DTS, CA, ESA, PP, SE, SMP), with authentication, role-based access, localization, and session tracking.

## Tech Stack

- .NET 8 (ASP.NET Core MVC)
- Entity Framework Core 8
- MySQL (Pomelo provider)
- ASP.NET Core Identity
- Razor Views + Bootstrap
- Localization (en-US, ar-SA)

## Main Features

- Identity-based login and role management
- Role seeding at startup: Admin, User, Manager
- Admin user auto-seeding on first run
- Session tracking middleware
- Training and operations modules under multiple controllers/views
- Multilingual UI support using resource files

## Prerequisites

- .NET 8 SDK
- MySQL Server
- Git (optional, for source control)

## Configuration

1. Update the database connection string in appsettings.json:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=Dashboard;user=YOUR_USER;password=YOUR_PASSWORD;"
  }
}
```

2. For production/security, do not keep real credentials in source files.
   - Prefer environment variables or user secrets.

## Database Setup

Run from the project root:

```powershell
dotnet restore
```

If migrations are already present (this project includes migrations), apply them:

```powershell
dotnet ef database update
```

If dotnet-ef is not installed:

```powershell
dotnet tool install --global dotnet-ef
```

## Run the App

```powershell
dotnet run
```

Default launch profile and URLs can be checked in Properties/launchSettings.json.

## Default Admin Account (Seeded)

On first startup, the app seeds this admin user in Program.cs:

- Email: admin@nloiq.com
- Password: Admin1234!

Change this immediately for real environments.

## Project Structure (High Level)

- Controllers: MVC controllers for modules and account/admin flows
- Data: DbContext and data access configuration
- Models: Identity and domain models
- Services: Session service abstractions/implementations
- Middleware: Session tracking middleware
- ViewModels: View models by module
- Views: Razor UI pages
- Resources: Localization resources
- Migrations: Entity Framework migrations
- wwwroot: Static assets

## Notes

- The app uses MySQL via Pomelo.EntityFrameworkCore.MySql.
- Localization is configured for en-US and ar-SA.
- Session and authentication are both enabled in middleware pipeline.
