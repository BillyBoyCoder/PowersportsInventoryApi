namespace PowersportsInventoryApi.Models;

/// <summary>
/// Represents a customer/prospect in the dealership system.
/// In a real DMS, this would connect to leads, sales, service history, etc.
/// </summary>
public class Customer
{
    public int Id { get; set; }
    
    // ===== Contact Information =====
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    
    // ===== Address =====
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    
    // ===== Customer Type =====
    public CustomerType Type { get; set; } = CustomerType.Prospect;
    
    // ===== Relationships =====
    // A customer can own multiple vehicles (purchase history)
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    
    // ===== Timestamps =====
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // ===== Computed Properties =====
    public string FullName => $"{FirstName} {LastName}";
}

/// <summary>
/// Tracks the customer's relationship with the dealership.
/// </summary>
public enum CustomerType
{
    Prospect,       // Lead, hasn't purchased yet
    Customer,       // Has made a purchase
    VIP,            // High-value repeat customer
    Inactive        // No activity in 2+ years
}
