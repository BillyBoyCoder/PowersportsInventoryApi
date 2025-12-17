using Microsoft.EntityFrameworkCore;
using PowersportsInventoryApi.Models;

namespace PowersportsInventoryApi.Data;

/// <summary>
/// Entity Framework DbContext - the bridge between your C# code and the database.
/// 
/// CONCEPT FOR WILLIAM: This is similar to Mongoose in Node.js, but more structured.
/// - In Mongoose: mongoose.model('Vehicle', vehicleSchema)
/// - In EF Core: DbSet<Vehicle> represents the vehicles table
/// </summary>
public class DealershipContext : DbContext
{
    // Constructor - receives configuration from dependency injection
    public DealershipContext(DbContextOptions<DealershipContext> options) : base(options)
    {
    }
    
    // ===== DbSets = Database Tables =====
    // Each DbSet<T> maps to a table in the database
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Customer> Customers => Set<Customer>();
    
    /// <summary>
    /// OnModelCreating - Configure the database schema.
    /// This is where you define relationships, indexes, constraints, etc.
    /// 
    /// CONCEPT: Similar to defining indexes and unique constraints in SQL Server,
    /// but done in C# code so it's version-controlled with your app.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // ===== Vehicle Configuration =====
        modelBuilder.Entity<Vehicle>(entity =>
        {
            // VIN must be unique (like a primary key for vehicles industry-wide)
            entity.HasIndex(v => v.VIN).IsUnique();
            
            // Stock number should be unique within the dealership
            entity.HasIndex(v => v.StockNumber).IsUnique();
            
            // Common search queries - add indexes for performance
            entity.HasIndex(v => v.Make);
            entity.HasIndex(v => v.Status);
            entity.HasIndex(v => new { v.Make, v.Model, v.Year }); // Composite index
            
            // Configure decimal precision for money fields
            // IMPORTANT: SQL Server needs precision defined for decimals
            entity.Property(v => v.MSRP).HasPrecision(18, 2);
            entity.Property(v => v.SellingPrice).HasPrecision(18, 2);
            entity.Property(v => v.DealerCost).HasPrecision(18, 2);
            
            // Relationship: Vehicle belongs to Customer (optional)
            entity.HasOne(v => v.Customer)
                  .WithMany(c => c.Vehicles)
                  .HasForeignKey(v => v.CustomerId)
                  .OnDelete(DeleteBehavior.SetNull); // If customer deleted, don't delete vehicle
        });
        
        // ===== Customer Configuration =====
        modelBuilder.Entity<Customer>(entity =>
        {
            // Index on email for quick lookups
            entity.HasIndex(c => c.Email);
            
            // Composite index for name searches
            entity.HasIndex(c => new { c.LastName, c.FirstName });
        });
        
        // ===== Seed Data (Optional) =====
        // Pre-populate some test data
        SeedData(modelBuilder);
    }
    
    /// <summary>
    /// Seed initial test data for development.
    /// This runs when you create/update the database with migrations.
    /// </summary>
    private void SeedData(ModelBuilder modelBuilder)
    {
        // Sample customers
        modelBuilder.Entity<Customer>().HasData(
            new Customer 
            { 
                Id = 1, 
                FirstName = "John", 
                LastName = "Rider",
                Email = "john.rider@email.com",
                Phone = "555-0101",
                City = "Nashville",
                State = "TN",
                Type = CustomerType.Customer
            },
            new Customer 
            { 
                Id = 2, 
                FirstName = "Sarah", 
                LastName = "Wheeler",
                Email = "sarah.w@email.com",
                Phone = "555-0102",
                City = "Memphis",
                State = "TN",
                Type = CustomerType.Prospect
            }
        );
        
        // Sample vehicles (inventory)
        modelBuilder.Entity<Vehicle>().HasData(
            new Vehicle
            {
                Id = 1,
                VIN = "1HD1KRM17NB123456",
                Make = "Harley-Davidson",
                Model = "Road King",
                Year = 2024,
                Color = "Vivid Black",
                VehicleType = "Motorcycle",
                MSRP = 21999.00m,
                SellingPrice = 21499.00m,
                Status = VehicleStatus.InStock,
                StockNumber = "HD-001",
                IsNew = true,
                IsFeatured = true,
                Description = "Iconic touring motorcycle with Milwaukee-Eight 107 engine"
            },
            new Vehicle
            {
                Id = 2,
                VIN = "JH2RC510XMK200001",
                Make = "Honda",
                Model = "CBR600RR",
                Year = 2024,
                Color = "Grand Prix Red",
                VehicleType = "Motorcycle",
                MSRP = 11999.00m,
                SellingPrice = 11799.00m,
                Status = VehicleStatus.InStock,
                StockNumber = "HON-001",
                IsNew = true,
                IsFeatured = true,
                Description = "Supersport motorcycle with 599cc inline-four engine"
            },
            new Vehicle
            {
                Id = 3,
                VIN = "4XARV09N6P8123456",
                Make = "Polaris",
                Model = "RZR XP 1000",
                Year = 2024,
                Color = "Orange Rust",
                VehicleType = "UTV",
                MSRP = 22499.00m,
                SellingPrice = 21999.00m,
                Status = VehicleStatus.OnOrder,
                StockNumber = "POL-001",
                IsNew = true,
                Description = "High-performance side-by-side with 110 HP"
            },
            new Vehicle
            {
                Id = 4,
                VIN = "1HD1FB418DB654321",
                Make = "Harley-Davidson",
                Model = "Sportster S",
                Year = 2022,
                Color = "Stone Washed White Pearl",
                VehicleType = "Motorcycle",
                MSRP = 14999.00m,
                SellingPrice = 12499.00m,
                DealerCost = 10500.00m,
                Status = VehicleStatus.InStock,
                StockNumber = "HD-002",
                IsNew = false,
                Mileage = 3200,
                CustomerId = 1, // Trade-in from John Rider
                Description = "Low-mileage trade-in, excellent condition"
            }
        );
    }
}
