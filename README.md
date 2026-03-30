# Shanura Cargo Services – Internal Management Portal

A modern, modular web application for Shanura Cargo Services built with .NET 8, Blazor Web App (Interactive Server), Entity Framework Core, and MSSQL Server.

## Project Structure (N-Tier)

```
ShanuraPortal.sln
├── ShanuraPortal.Core         # Domain Entities (IouRequest, JobLog, AttendanceRecord)
├── ShanuraPortal.Data         # EF Core DbContext, Services, Migrations
└── ShanuraPortal.Web          # Blazor Web App UI (Pages, Layout, CSS)
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [SQL Server](https://www.microsoft.com/en-us/sql-server/) (LocalDB, Express, or full)
- [dotnet-ef CLI tools](https://learn.microsoft.com/ef/core/cli/dotnet) (see below)

## Setup Instructions

### 1. Configure the Database Connection

Open `ShanuraPortal.Web/appsettings.json` and update the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ShanuraPortalDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

**For a full SQL Server instance**, use:
```
Server=YOUR_SERVER_NAME;Database=ShanuraPortalDb;Trusted_Connection=True;
```

### 2. Install EF Core CLI Tools (one-time)

```bash
dotnet tool install --global dotnet-ef --version 8.0.0
```

### 3. Create the Database

From the root of the solution, run:

```bash
dotnet ef migrations add InitialCreate --project ShanuraPortal.Data --startup-project ShanuraPortal.Web
dotnet ef database update --project ShanuraPortal.Data --startup-project ShanuraPortal.Web
```

> **Note:** The app is also configured to auto-apply migrations on startup (`dbContext.Database.Migrate()`), so if LocalDB is configured correctly, the database will be created automatically when you first run the app.

### 4. Run the Application

```bash
cd ShanuraPortal.Web
dotnet run
```

Then open your browser and navigate to `https://localhost:5001` (or the port shown in the terminal).

---

## Modules

| Module | URL | Description |
|---|---|---|
| Dashboard | `/` | Overview with live stats and quick access cards |
| IOU / Petty Cash | `/iou` | CRUD for employee IOU requests with status tracking |
| Job Register | `/jobs` | Digital logbook for all cargo job entries |
| Attendance | `/attendance` | Daily check-in/check-out time tracking |

---

## Adding Future Modules

1. Add a new entity class to **`ShanuraPortal.Core/Entities/`**
2. Add a `DbSet<>` property to **`ShanuraPortal.Data/ApplicationDbContext.cs`**
3. Create a service interface + implementation in **`ShanuraPortal.Data/Services/`**
4. Register the service in **`ShanuraPortal.Web/Program.cs`**
5. Create a new Razor page in **`ShanuraPortal.Web/Components/Pages/`**
6. Add a new EF migration: `dotnet ef migrations add <MigrationName> --project ShanuraPortal.Data --startup-project ShanuraPortal.Web`
7. Apply the migration: `dotnet ef database update --project ShanuraPortal.Data --startup-project ShanuraPortal.Web`

---

## Technology Stack

| Layer | Technology |
|---|---|
| UI Framework | Blazor Web App (.NET 8, Interactive Server) |
| Styling | Vanilla CSS design system (dark mode, Inter font) |
| Icons | Font Awesome 6 |
| Database | MS SQL Server |
| ORM | Entity Framework Core 8 (Code-First) |
| Architecture | N-Tier (Core / Data / Web) |
