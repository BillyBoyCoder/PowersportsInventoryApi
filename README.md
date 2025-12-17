# Powersports Inventory API

A RESTful API for managing powersports dealership inventory, built with **ASP.NET Core 8** and **Entity Framework Core**. This project demonstrates backend development skills relevant to Dealer Management Systems (DMS) in the powersports industry.

## 🏍️ Project Overview

This API simulates core functionality found in dealership management systems like DX1, managing:
- **Major Units** (motorcycles, ATVs, UTVs) - full CRUD operations
- **Customers** - prospect and customer management
- **Inventory Status** - tracking vehicle lifecycle (On Order → In Stock → Sold)

## 🛠️ Tech Stack

- **Framework:** ASP.NET Core 8 Web API
- **ORM:** Entity Framework Core 8
- **Database:** SQL Server / Azure SQL
- **Documentation:** Swagger/OpenAPI
- **Architecture:** RESTful API with DTO pattern

## 📁 Project Structure

```
PowersportsInventoryApi/
├── Controllers/
│   ├── VehiclesController.cs    # Vehicle CRUD + search/filter
│   └── CustomersController.cs   # Customer management
├── Models/
│   ├── Vehicle.cs               # Vehicle entity with lifecycle status
│   └── Customer.cs              # Customer entity
├── DTOs/
│   └── DTOs.cs                  # Data Transfer Objects for API
├── Data/
│   └── DealershipContext.cs     # EF Core DbContext + seed data
├── Program.cs                   # Application entry point
├── appsettings.json             # Configuration
└── README.md
```

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server/Azure SQL)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/YourUsername/PowersportsInventoryApi.git
   cd PowersportsInventoryApi
   ```

2. **Update the connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=PowersportsInventory;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Open Swagger UI**
   Navigate to `https://localhost:5001` (or the URL shown in terminal)

## 📋 API Endpoints

### Vehicles

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/vehicles` | Get all vehicles (with optional filters) |
| GET | `/api/vehicles/{id}` | Get vehicle by ID |
| GET | `/api/vehicles/vin/{vin}` | Get vehicle by VIN |
| GET | `/api/vehicles/featured` | Get featured vehicles |
| GET | `/api/vehicles/stats` | Get inventory statistics |
| POST | `/api/vehicles` | Create new vehicle |
| PUT | `/api/vehicles/{id}` | Update vehicle |
| DELETE | `/api/vehicles/{id}` | Delete vehicle |

#### Query Parameters (GET /api/vehicles)

- `make` - Filter by manufacturer (Honda, Harley-Davidson, etc.)
- `model` - Filter by model name
- `year` - Filter by year
- `vehicleType` - Filter by type (Motorcycle, ATV, UTV)
- `status` - Filter by status (OnOrder, InStock, Sold)
- `minPrice` / `maxPrice` - Price range filter
- `isNew` - Filter new vs used
- `isFeatured` - Filter featured units

### Customers

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/customers` | Get all customers |
| GET | `/api/customers/{id}` | Get customer by ID |
| GET | `/api/customers/{id}/vehicles` | Get customer's vehicles |
| POST | `/api/customers` | Create new customer |
| PUT | `/api/customers/{id}` | Update customer |
| DELETE | `/api/customers/{id}` | Delete customer |

## 🔧 Example Requests

### Create a Vehicle
```bash
curl -X POST https://localhost:5001/api/vehicles \
  -H "Content-Type: application/json" \
  -d '{
    "vin": "1HD1KRM17NB999999",
    "make": "Harley-Davidson",
    "model": "Street Glide",
    "year": 2024,
    "color": "Vivid Black",
    "vehicleType": "Motorcycle",
    "msrp": 27999.00,
    "sellingPrice": 27499.00,
    "isNew": true,
    "isFeatured": true
  }'
```

### Search Vehicles
```bash
# Get all Hondas under $15,000
curl "https://localhost:5001/api/vehicles?make=Honda&maxPrice=15000"

# Get all in-stock motorcycles
curl "https://localhost:5001/api/vehicles?vehicleType=Motorcycle&status=InStock"
```

## 🏗️ Key Concepts Demonstrated

### Entity Framework Core
- Code-first database design
- Fluent API configuration
- Relationships (one-to-many)
- Indexes for query optimization
- Seed data for development

### API Best Practices
- DTO pattern (separating API contracts from database entities)
- Proper HTTP status codes (201 Created, 204 No Content, 404 Not Found)
- Query parameter filtering
- Swagger documentation

### Domain Knowledge
- Vehicle lifecycle management (OnOrder → InStock → Sold)
- VIN-based lookups (industry standard)
- Customer relationship tracking
- Inventory statistics/reporting

## 🚧 Future Enhancements

- [ ] JWT Authentication
- [ ] Parts & Accessories module
- [ ] Service/Work Order management
- [ ] React frontend
- [ ] Azure deployment
- [ ] Unit tests

## 👤 Author

**William Cook**
- LinkedIn: [william-cook-5a656537b](https://www.linkedin.com/in/william-cook-5a656537b)
- GitHub: [BillyBoyCoder](https://github.com/BillyBoyCoder)

## 📄 License

This project is open source and available under the [MIT License](LICENSE).
