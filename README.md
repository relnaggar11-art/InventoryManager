# Inventory Manager

An ASP.NET Core MVC web application for managing products, suppliers, categories, and brands using Entity Framework Core Code First and SQL Server.

## Technology Stack & .NET Version

- **.NET Version:** .NET 8 (`net8.0`)
- **Framework:** ASP.NET Core MVC
- **ORM:** Entity Framework Core 8.0.11 (Code First)
- **Database:** SQL Server / SQL Server LocalDB
- **Frontend:** Razor Views, Bootstrap 5, Fetch API (AJAX for Categories & Brands)

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or newer .NET SDK with .NET 8 runtime)
- SQL Server or SQL Server Express LocalDB (`(localdb)\MSSQLLocalDB`)
- EF Core CLI (`dotnet tool restore` uses the included `dotnet-tools.json` local manifest for `dotnet-ef` `8.0.11`, or a global `dotnet-ef` installation)

## SQL Server Configuration

The default connection string in `appsettings.json` uses SQL Server LocalDB with Windows Integrated Authentication (no passwords or secrets stored in source control):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=InventoryManagerDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

If you use a different SQL Server instance, update `DefaultConnection` in `appsettings.json` or `appsettings.Development.json` (or override it via User Secrets / environment variables).

## Applying EF Core Migrations

From the `InventoryManager` project directory:

1. Restore local tools and dependencies:
   ```bash
   dotnet tool restore
   dotnet restore
   ```
2. Apply migrations to create the database schema:
   ```bash
   dotnet tool run dotnet-ef database update
   ```

## Seeding the Database

Reproducible seed data is located in `Data/DbInitializer.cs` and includes:
- 6 Categories (5 referenced, 1 unreferenced)
- 6 Brands (5 referenced, 1 unreferenced)
- 6 Suppliers (5 referenced, 1 unreferenced)
- 12 Products (including 1 out-of-stock product and 3 low-stock products)

Database migrations and idempotent seeding run automatically on application startup when the tables are empty. You can also apply migrations and seed explicitly without starting the web server:

```bash
dotnet run -- --seed
```

## Running the Application

From the `InventoryManager` project directory:

```bash
dotnet run
```

Then open the URL printed in the console (for example, `https://localhost:xxxx` or `http://localhost:xxxx`).

## Implemented Modules

- **Dashboard (`/`)**: Live SQL Server totals for products, suppliers, categories, and brands, plus up to 5 low-stock products (`StockQuantity <= 5`).
- **Products (`/Products`)**: Standard MVC CRUD with Name/SKU search, Category and Supplier filters, stock status badges, and 5-per-page pagination.
- **Suppliers (`/Suppliers`)**: Standard MVC CRUD with Name/Email search, pagination, linked product count on Details, and link to filtered Products.
- **Categories (`/Categories`)**: AJAX CRUD with Bootstrap modal, partial views, live search, pagination, antiforgery validation, and restricted delete enforcement.
- **Brands (`/Brands`)**: AJAX CRUD with the same modal, partial view, search, pagination, validation, and delete protection behavior as Categories.
