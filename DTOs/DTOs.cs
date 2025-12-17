using PowersportsInventoryApi.Models;

namespace PowersportsInventoryApi.DTOs;

// ============================================================================
// DTOs (Data Transfer Objects)
// 
// CONCEPT FOR WILLIAM: DTOs are like the request/response body validation 
// schemas you'd use in Express.js, but they're types instead of middleware.
// 
// Why use DTOs instead of the Model directly?
// 1. Security: Don't expose internal fields (like DealerCost) to the public API
// 2. Flexibility: API shape can differ from database shape
// 3. Validation: Control exactly what data comes in
// ============================================================================

// ===== VEHICLE DTOs =====

/// <summary>
/// What we send back when someone requests vehicle data.
/// Notice: No DealerCost - that's internal information!
/// </summary>
public record VehicleDto(
    int Id,
    string VIN,
    string Make,
    string Model,
    int Year,
    string? Color,
    string VehicleType,
    decimal MSRP,
    decimal SellingPrice,
    string Status,
    string? StockNumber,
    string? Description,
    bool IsNew,
    bool IsFeatured,
    int? Mileage,
    DateTime? DateReceived,
    CustomerSummaryDto? Customer
);

/// <summary>
/// What we accept when creating a new vehicle.
/// ID is auto-generated, so we don't accept it.
/// </summary>
public record CreateVehicleDto(
    string VIN,
    string Make,
    string Model,
    int Year,
    string? Color,
    string VehicleType,
    decimal MSRP,
    decimal SellingPrice,
    decimal? DealerCost,
    string? StockNumber,
    string? Description,
    bool IsNew = true,
    bool IsFeatured = false,
    int? Mileage = null
);

/// <summary>
/// What we accept when updating a vehicle.
/// All fields optional - only update what's provided.
/// </summary>
public record UpdateVehicleDto(
    string? Color = null,
    decimal? SellingPrice = null,
    decimal? DealerCost = null,
    string? Status = null,
    string? Description = null,
    bool? IsFeatured = null,
    int? Mileage = null,
    int? CustomerId = null
);

/// <summary>
/// Compact vehicle info for lists and summaries.
/// </summary>
public record VehicleSummaryDto(
    int Id,
    string Make,
    string Model,
    int Year,
    decimal SellingPrice,
    string Status,
    bool IsNew
);


// ===== CUSTOMER DTOs =====

/// <summary>
/// Full customer details for individual customer requests.
/// </summary>
public record CustomerDto(
    int Id,
    string FirstName,
    string LastName,
    string FullName,
    string? Email,
    string? Phone,
    string? City,
    string? State,
    string Type,
    IEnumerable<VehicleSummaryDto> Vehicles
);

/// <summary>
/// What we accept when creating a new customer.
/// </summary>
public record CreateCustomerDto(
    string FirstName,
    string LastName,
    string? Email = null,
    string? Phone = null,
    string? Address = null,
    string? City = null,
    string? State = null,
    string? ZipCode = null
);

/// <summary>
/// What we accept when updating a customer.
/// </summary>
public record UpdateCustomerDto(
    string? FirstName = null,
    string? LastName = null,
    string? Email = null,
    string? Phone = null,
    string? Address = null,
    string? City = null,
    string? State = null,
    string? ZipCode = null,
    string? Type = null
);

/// <summary>
/// Compact customer info when embedded in other responses.
/// </summary>
public record CustomerSummaryDto(
    int Id,
    string FullName,
    string? Email,
    string? Phone
);


// ===== SEARCH / FILTER DTOs =====

/// <summary>
/// Query parameters for searching/filtering vehicles.
/// These map to query string parameters: GET /api/vehicles?make=Honda&minPrice=5000
/// </summary>
public record VehicleSearchParams(
    string? Make = null,
    string? Model = null,
    int? Year = null,
    string? VehicleType = null,
    string? Status = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    bool? IsNew = null,
    bool? IsFeatured = null
);
