namespace PowersportsInventoryApi.Models;

/// <summary>
/// Represents a major unit (motorcycle, ATV, UTV, etc.) in the dealership inventory.
/// In DMS terminology, these are called "Major Units" as opposed to parts/accessories.
/// </summary>
public class Vehicle
{
    public int Id { get; set; }
    
    // ===== Basic Vehicle Info =====
    public string VIN { get; set; } = string.Empty;           // Vehicle Identification Number (unique)
    public string Make { get; set; } = string.Empty;          // e.g., "Honda", "Harley-Davidson", "Polaris"
    public string Model { get; set; } = string.Empty;         // e.g., "CBR600RR", "Sportster", "RZR"
    public int Year { get; set; }
    public string? Color { get; set; }
    public string VehicleType { get; set; } = string.Empty;   // "Motorcycle", "ATV", "UTV", "Snowmobile", etc.
    
    // ===== Pricing =====
    public decimal MSRP { get; set; }                         // Manufacturer's Suggested Retail Price
    public decimal SellingPrice { get; set; }                 // Dealer's actual selling price
    public decimal? DealerCost { get; set; }                  // What the dealer paid (optional, internal use)
    
    // ===== Inventory Status =====
    // This tracks the vehicle lifecycle - crucial for dealership operations
    public VehicleStatus Status { get; set; } = VehicleStatus.OnOrder;
    
    public DateTime? DateReceived { get; set; }               // When unit arrived at dealership
    public DateTime? DateSold { get; set; }                   // When unit was sold
    
    // ===== Additional Details =====
    public int? Mileage { get; set; }                         // Odometer reading (for used units)
    public string? StockNumber { get; set; }                  // Dealer's internal stock number
    public string? Description { get; set; }                  // Marketing description
    public bool IsNew { get; set; } = true;                   // New vs Used
    public bool IsFeatured { get; set; } = false;             // Show on website homepage
    
    // ===== Relationships =====
    public int? CustomerId { get; set; }                      // Buyer (null if not sold)
    public Customer? Customer { get; set; }                   // Navigation property
    
    // ===== Timestamps =====
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Represents the lifecycle status of a vehicle in the dealership.
/// This is a key concept in DMS systems - tracking where a unit is in its journey.
/// </summary>
public enum VehicleStatus
{
    OnOrder,        // Ordered from manufacturer, not yet received
    InTransit,      // Shipped, on the way to dealership
    InStock,        // At the dealership, available for sale
    Sold,           // Sale completed
    Delivered,      // Handed over to customer
    TradeIn         // Received as trade-in, pending inspection
}
