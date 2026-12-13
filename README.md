# Inventory Manager
# Inventory Manager

## Project Screenshots

### Dashboard
![Dashboard](Screenshots/Dashboard.png)

### Products Search & Pagination
![Products Search](Screenshots/Products-Search.png)

### AJAX Validation
![AJAX Validation](Screenshots/AJAX-Validation.png)

An ASP.NET Core MVC inventory management application built with .NET 9, Entity Framework Core Code First, SQL Server, Razor Views, Bootstrap 5, and Fetch API.

## Features

- Dashboard with live totals and up to five low-stock products.
- Standard full-page MVC CRUD for Products and Suppliers.
- AJAX CRUD for Categories and Brands using Fetch API and Bootstrap modals.
- Server-side search and pagination (5 records per page).
- Product filters by Category and Supplier.
- Validation, unique indexes, restricted foreign-key deletes, and antiforgery validation.
- Demo seed data: 12 products and at least 6 suppliers, categories, and brands.

## Prerequisites

- .NET 9 SDK
- SQL Server (LocalDB or SQL Server Express)
- Visual Studio 2022 or VS Code
- EF Core CLI: `dotnet tool install --global dotnet-ef --version 9.0.11`

## SQL Server configuration

Edit `ConnectionStrings:DefaultConnection` in `appsettings.json` to match your SQL Server instance. The default is:

`Server=localhost\SQLEXPRESS01;Database=InventoryManagerDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

Do not commit passwords or production credentials. For deployments, use User Secrets or environment variables.

## Create the initial migration and database

From the folder containing `InventoryManager.csproj`:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 9.0.11
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

The application applies available migrations on startup and inserts demo data if the database is empty. The seed data includes zero-stock and low-stock products, plus unreferenced lookup records.

## Run

```bash
dotnet run
```

Open the HTTPS URL printed in the terminal.

## Main routes

- `/Dashboard`
- `/Products`
- `/Suppliers`
- `/Categories`
- `/Brands`

## Screenshots

Add the required screenshots to `docs/screenshots/` before submission:

1. Dashboard
2. Products search with pagination
3. AJAX Create or Edit form displaying a validation error

## Notes

The optional CSV export challenge is not included in this baseline.
