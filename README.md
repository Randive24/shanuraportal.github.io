# Shanura Cargo Services – Internal Management Portal

An internal web portal built for Shanura Cargo Services to manage day-to-day operations including job entries, employee IOU requests, attendance tracking, and invoice management.

Built with .NET 8, Blazor Web App (Interactive Server), Entity Framework Core, and SQLite.

---

## Project Structure

```
ShanuraPortal.slnx
├── ShanuraPortal.Core         # Domain entities
├── ShanuraPortal.Data         # EF Core DbContext, services, migrations
└── ShanuraPortal.Web          # Blazor UI – pages, layout, CSS
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [dotnet-ef CLI tools](https://learn.microsoft.com/ef/core/cli/dotnet)

```bash
dotnet tool install --global dotnet-ef
```

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/Randive24/shanuraportal.github.io.git
cd shanuraportal.github.io
```

### 2. Set up the database

The app uses **SQLite** (file-based, no server needed). The database will be created automatically on first run via EF Core migrations.

If you want to apply migrations manually:

```bash
dotnet ef database update --project ShanuraPortal.Data --startup-project ShanuraPortal.Web
```

The connection string in `ShanuraPortal.Web/appsettings.json` is:

```json
"ConnectionStrings": {
  "DefaultConnection": "DataSource=shanuraportal.db"
}
```

### 3. Run the application

```bash
cd ShanuraPortal.Web
dotnet run
```

Then open your browser at `http://localhost:5099`.

---

## Modules

| Module | Route | Description |
|---|---|---|
| Dashboard | `/` | Overview with live stats and quick-access cards |
| IOU / Petty Cash | `/iou` | Employee IOU requests with status tracking |
| Job Register | `/jobs` | Digital logbook for all cargo job entries |
| Attendance | `/attendance` | Daily check-in/check-out time tracking |
| Invoices | `/invoices` | Invoice creation, editing, and print view |

---

## Adding New Modules

1. Add a new entity class to `ShanuraPortal.Core/Entities/`
2. Add a `DbSet<>` to `ShanuraPortal.Data/ApplicationDbContext.cs`
3. Create a service interface and implementation in `ShanuraPortal.Data/Services/`
4. Register the service in `ShanuraPortal.Web/Program.cs`
5. Create a new Razor page in `ShanuraPortal.Web/Components/Pages/`
6. Generate and apply the EF migration:

```bash
dotnet ef migrations add <MigrationName> --project ShanuraPortal.Data --startup-project ShanuraPortal.Web
dotnet ef database update --project ShanuraPortal.Data --startup-project ShanuraPortal.Web
```

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | Blazor Web App – .NET 8, Interactive Server |
| Styling | Vanilla CSS, dark mode, Inter font |
| Icons | Font Awesome 6 |
| Database | SQLite (via EF Core – code-first) |
| Architecture | N-Tier: Core / Data / Web |
