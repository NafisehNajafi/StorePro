# StorePro

A polished store management web application built with **ASP.NET Core Razor Pages**, **C#**, **Entity Framework Core** and **SQL Server**. It manages products, customers and orders, keeps stock correct inside database transactions, and reports on sales.

**Screenshot description:** the Create & Manage Products page - dark sidebar navigation, two-column product form with image upload area, searchable products list with Active/Inactive status badges and Edit/Delete actions, and a success message after saving.

## Features

- **Dashboard** - product/customer/order counts, total revenue, low-stock alerts, recent orders
- **Products** - create, edit (loads into the form), delete with confirmation, search/filter, unique SKU validation, Active/Inactive status, success messages
- **Customers** - create, edit, delete (customers with orders are protected from deletion)
- **Orders** - create an order for a customer and product; stock is checked and decremented and the total calculated on the server, all inside a transaction
- **Reports** - sales by product, monthly sales, top customers and low stock, implemented with LINQ (`Services/ReportService.cs`) and matching T-SQL plus a stored procedure (`sql/reporting-queries.sql`)
- **Seed data** - Coffee, Sugar, Tea, Rice and Honey, sample customers and orders, created automatically on first run
- **Validation** - data annotations, model-state checks and friendly error messages
- **Clean structure** - Models / Data / Services / Pages / wwwroot / sql, dependency injection, async EF Core throughout

## Tech stack

- ASP.NET Core Razor Pages (.NET 8)
- C#
- Entity Framework Core 8
- SQL Server (LocalDB by default)
- HTML / CSS (custom design system, no framework)
- GitHub Actions CI build

## Getting started

Prerequisites: .NET 8 SDK and SQL Server LocalDB (installed with Visual Studio).

```bash
git clone https://github.com/NafisehNajafi/StorePro.git
cd StorePro
dotnet run
```

Then open the URL shown in the terminal (for example `https://localhost:5001`). The database `StoreProDb` is created and seeded automatically on first run - no migration step is needed to try it.

To use your own SQL Server, change `ConnectionStrings:DefaultConnection` in `appsettings.json`.

To create EF Core migrations instead of the automatic first-run creation:

```bash
dotnet tool install --global dotnet-ef --version 8.*
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Project structure

```
StorePro/
  Models/      Product, Customer, Order, OrderItem
  Data/        AppDbContext (unique SKU index), SeedData
  Services/    OrderService (transactional orders), ReportService (LINQ reports)
  Pages/       Dashboard, Products, Customers, Orders, Reports
  wwwroot/     CSS design system
  sql/         T-SQL reporting queries and stored procedure
  .github/     GitHub Actions build workflow
```

## Author

Built by **Nafiseh Najafi** - software developer with experience in C#, .NET, SQL Server and T-SQL, sales and inventory systems.
