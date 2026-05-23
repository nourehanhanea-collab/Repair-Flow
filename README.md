# RepairFlow

A desktop application for managing an electronics-repair workshop: intake, repair tracking, spare-parts inventory, customer receipts, and a reporting dashboard. The UI is Arabic / right-to-left.

Built with **.NET 8 WinForms** on a layered architecture (Models → DAL → BLL → UI) backed by **EF Core** and **SQL Server**.

---

## Features

- **Authentication** — login & registration with hashed passwords (split-panel branded UI).
- **Repair orders** — intake new devices, track status (وارد جديد · قيد الفحص · تحت الإصلاح · جاهز · تم التسليم), filter and paginate, edit details inline.
- **Spare parts** — per-device parts with quantities and pricing; standalone inventory management (add / edit / delete).
- **Receipts** — generate, preview and print receipts; configurable save folder; QR code on each receipt.
- **Dashboard** — repair statistics and charts (LiveCharts).
- **WhatsApp** — one-click status message to the customer.
- **Backup & restore** — export/import the dataset to JSON.

## Tech stack

| Layer | Project | Responsibility |
|-------|---------|----------------|
| Models | `RepairFlow.Models` | Entities (`Device`, `Customer`, `SparePart`, `AppUser`, …) |
| Data access | `RepairFlow.DAL` | EF Core `AppDbContext`, repositories, seed data |
| Business logic | `RepairFlow.BLL` | Services & interfaces (`IDeviceService`, `IPrintService`, …) |
| UI | `RepairFlow.UI` | WinForms forms, theme & helpers |

Key packages: `Guna.UI2.WinForms`, `FontAwesome.Sharp`, `LiveChartsCore.SkiaSharpView.WinForms`, `Microsoft.EntityFrameworkCore.SqlServer`.

## Requirements

- Visual Studio 2022+ (or the .NET 8 SDK)
- .NET 8 SDK — target framework `net8.0-windows`
- SQL Server (LocalDB is fine)

## Getting started

```bash
# from the folder containing RepairFlow.sln
dotnet restore
dotnet build
dotnet run --project RepairFlow.UI
```

Or open `RepairFlow.sln` in Visual Studio and press **F5**.

On first launch the app **applies EF Core migrations automatically** and seeds sample data (customers, devices, spare parts) — no manual database setup required.

> **Tip:** when rebuilding, close any running instance of the app first. WinForms holds a lock on `RepairFlow.UI.exe`, and a build while it's running fails the copy step (you keep running the old binary).

## Database / connection string

The connection string lives in `RepairFlow.DAL/AppDbContext.cs`:

```csharp
optionsBuilder.UseSqlServer(
    "Server=(localdb)\\mssqllocaldb;Database=RepairFlowDB;Trusted_Connection=True;");
```

Edit it to point at a different SQL Server instance if needed (for example `Server=.;…;TrustServerCertificate=True;` for a full SQL Server install).

## Project layout

```
RepairFlow.sln
├── RepairFlow.Models   # entities & enums
├── RepairFlow.DAL      # AppDbContext, repositories, migrations, seed
├── RepairFlow.BLL      # services + interfaces
└── RepairFlow.UI       # WinForms UI
    ├── Forms           # LoginForm, RegisterForm, MainForm, ReciptForm, Inventory, Dashboard…
    ├── UiTheme.cs      # centralized color palette
    ├── UiPolish.cs     # rounded-corner / shape helpers
    └── Notify.cs       # consistent MessageBox wrappers
```

## UI conventions

- **Colors** come from `UiTheme` — add or change palette values there rather than hard-coding `Color.FromArgb(...)`.
- **Dialogs** go through `Notify.Success / Info / Warn / Error / Confirm` for consistent titles and icons.
- **Rounded controls / shapes** use `UiPolish.RoundCorners(...)` / `UiPolish.RoundedRect(...)`.
