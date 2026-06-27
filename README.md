# Inventory Management System

An ASP.NET MVC 6 application for managing inventory with Entity Framework Core and SQL Server.

## Features

- **Product Management**: Create, read, update, and delete products
- **Supplier Management**: Manage suppliers with contact information
- **Stock Transactions**: Track stock movements (in/out)
- **Validation**: Data validation using Data Annotations
- **Responsive UI**: Bootstrap-based responsive interface

## Project Structure

```
invomanApp/
├── Models/                    # Entity models
│   ├── Product.cs
│   ├── Supplier.cs
│   └── StockTransaction.cs
├── Controllers/              # MVC Controllers
│   ├── ProductsController.cs
│   ├── SuppliersController.cs
│   ├── StockController.cs
│   └── HomeController.cs
├── Views/                    # Razor Views
│   ├── Products/
│   ├── Suppliers/
│   ├── Stock/
│   ├── Home/
│   └── Shared/
├── Data/                     # Database context
│   └── InventoryDbContext.cs
├── Program.cs                # Main entry point
├── appsettings.json          # Configuration
└── invomanApp.csproj         # Project file
```

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK or later
- SQL Server (Local or Express)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone or Open the Project**
   ```bash
   cd invomanApp
   ```

2. **Install Dependencies**
   ```bash
   dotnet restore
   ```

3. **Update Connection String** (if needed)
   - Edit `appsettings.json`
   - Modify `DefaultConnection` with your SQL Server connection string

4. **Create Database**
   ```bash
   dotnet ef migrations add InitialMigration
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

6. **Access the Application**
   - Open browser and navigate to `https://localhost:5001` (or the port shown in terminal)

## Database Schema

### Products Table
- ProductId (Primary Key)
- Name (Required, max 100 chars)
- Price (Required, decimal)
- Quantity (Required, int)
- SupplierId (Foreign Key)

### Suppliers Table
- SupplierId (Primary Key)
- Name (Required, max 100 chars)
- Phone (Required, phone validation)
- Address (Optional, max 200 chars)

### StockTransactions Table
- TransactionId (Primary Key)
- ProductId (Foreign Key)
- TransactionType (In/Out)
- Quantity (Required, int)
- TransactionDate (Required)
- Notes (Optional, max 500 chars)

## API Endpoints (Future Implementation)

- `GET /api/products` - List all products
- `GET /api/products/{id}` - Get product details
- `POST /api/products` - Create product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

- `GET /api/suppliers` - List all suppliers
- `GET /api/suppliers/{id}` - Get supplier details
- `POST /api/suppliers` - Create supplier
- `PUT /api/suppliers/{id}` - Update supplier
- `DELETE /api/suppliers/{id}` - Delete supplier

- `GET /api/stock` - List all transactions
- `POST /api/stock` - Record transaction

## Development Guidelines

- Use Entity Framework Core for database operations
- Apply Data Annotations for model validation
- Follow CRUD pattern for all controllers
- Use Razor views for UI
- Implement Repository pattern where applicable

## Technologies Used

- **Framework**: ASP.NET MVC 6
- **ORM**: Entity Framework Core 8.0
- **Database**: SQL Server
- **UI**: Bootstrap 5
- **Language**: C# 12

## License

This project is open source and available under the MIT License.
