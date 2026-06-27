<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

## Inventory Management System - ASP.NET MVC + EF Core

### Project Overview
This is an Inventory Management System built with:
- **Framework**: ASP.NET MVC 6
- **Database**: Entity Framework Core with SQL Server
- **Modules**: Products, Suppliers, Stock Transactions

### Project Structure
```
invomanApp/
├── Models/                    # Entity models
│   ├── Product.cs
│   ├── Supplier.cs
│   └── StockTransaction.cs
├── Controllers/              # MVC Controllers
│   ├── ProductsController.cs
│   ├── SuppliersController.cs
│   └── StockController.cs
├── Views/                    # MVC Views
│   ├── Products/
│   ├── Suppliers/
│   └── Stock/
├── Data/                     # Database context
│   └── InventoryDbContext.cs
├── Program.cs                # Main entry point
├── appsettings.json          # Configuration
└── invomanApp.csproj         # Project file
```

### Development Guidelines
- Use EntityFramework Core for database operations
- Apply Data Annotations for model validation
- Follow CRUD pattern for all controllers
- Create Views using Razor templates
- Implement Repository pattern where applicable

### Key Components
1. **Products**: Name, Price, Quantity, Supplier reference
2. **Suppliers**: Name, Phone, Address
3. **StockTransactions**: Type (In/Out), Date, Quantity, Product reference
