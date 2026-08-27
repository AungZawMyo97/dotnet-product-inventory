# SDL Stock Desk

ASP.NET Core MVC inventory app for managing products and Kyat prices. Product data is stored in SQL Server and accessed with Dapper.

## What It Does

- Lists products and prices on the homepage
- Adds new products
- Edits existing products
- Deletes products after confirmation
- Filters the product list with jQuery

## Requirements

- .NET 8 SDK or newer
- SQL Server LocalDB, SQL Server Express, or SQL Server Developer Edition

## Database

The default connection string uses LocalDB:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ProductInventoryDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;MultipleActiveResultSets=True"
```

When the app starts, it automatically:

- creates `ProductInventoryDb` if it does not exist
- creates `dbo.Products` if it does not exist
- inserts sample products if the table is empty

For a different SQL Server instance, update `ConnectionStrings:DefaultConnection` in `appsettings.json`.

## Run

From the project folder:

```powershell
dotnet restore
dotnet build ProductInventory.sln
dotnet run
```

Open `https://localhost:7051`. The HTTP fallback is `http://localhost:5210`.

## Visual Studio

1. Open `ProductInventory.sln`.
2. Confirm SQL Server LocalDB is installed.
3. Select the `https` profile.
4. Press `F5` or click Run.
5. Open `https://localhost:7051`.

## Main Files

- `Controllers/ProductsController.cs` - product CRUD actions
- `Data/ProductRepository.cs` - Dapper queries
- `Data/DatabaseInitializer.cs` - automatic database/table setup
- `Models/Product.cs` - product entity
- `ViewModels/ProductEditorViewModel.cs` - form validation
- `Views/Products` - Razor views
- `database/schema.sql` - optional manual database script
