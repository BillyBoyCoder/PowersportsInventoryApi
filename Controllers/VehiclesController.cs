using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowersportsInventoryApi.Data;
using PowersportsInventoryApi.DTOs;
using PowersportsInventoryApi.Models;

namespace PowersportsInventoryApi.Controllers;

// ============================================================================
// VehiclesController
// 
// CONCEPT FOR WILLIAM: This is similar to an Express.js router, but as a class.
// 
// Express.js equivalent:
//   router.get('/vehicles', getAllVehicles);
//   router.get('/vehicles/:id', getVehicleById);
//   router.post('/vehicles', createVehicle);
// 
// In ASP.NET Core, we use attributes like [HttpGet] and [HttpPost] instead.
// ============================================================================

[ApiController]
[Route("api/[controller]")]  // This makes the route: /api/vehicles
public class VehiclesController : ControllerBase
{
    private readonly DealershipContext _context;
    private readonly ILogger<VehiclesController> _logger;

    // Constructor Dependency Injection - similar to how you'd pass dependencies in Node.js
    public VehiclesController(DealershipContext context, ILogger<VehiclesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ===== GET /api/vehicles =====
    // Get all vehicles with optional filtering
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VehicleDto>>> GetVehicles(
        [FromQuery] VehicleSearchParams searchParams)
    {
        _logger.LogInformation("Getting vehicles with filters: {@SearchParams}", searchParams);

        // Start with all vehicles
        var query = _context.Vehicles
            .Include(v => v.Customer)  // Eager load customer data
            .AsQueryable();

        // Apply filters if provided
        // CONCEPT: This is building a dynamic SQL query - EF translates this to SQL
        if (!string.IsNullOrEmpty(searchParams.Make))
            query = query.Where(v => v.Make.ToLower().Contains(searchParams.Make.ToLower()));
        
        if (!string.IsNullOrEmpty(searchParams.Model))
            query = query.Where(v => v.Model.ToLower().Contains(searchParams.Model.ToLower()));
        
        if (searchParams.Year.HasValue)
            query = query.Where(v => v.Year == searchParams.Year.Value);
        
        if (!string.IsNullOrEmpty(searchParams.VehicleType))
            query = query.Where(v => v.VehicleType.ToLower() == searchParams.VehicleType.ToLower());
        
        if (!string.IsNullOrEmpty(searchParams.Status))
        {
            if (Enum.TryParse<VehicleStatus>(searchParams.Status, true, out var status))
                query = query.Where(v => v.Status == status);
        }
        
        if (searchParams.MinPrice.HasValue)
            query = query.Where(v => v.SellingPrice >= searchParams.MinPrice.Value);
        
        if (searchParams.MaxPrice.HasValue)
            query = query.Where(v => v.SellingPrice <= searchParams.MaxPrice.Value);
        
        if (searchParams.IsNew.HasValue)
            query = query.Where(v => v.IsNew == searchParams.IsNew.Value);
        
        if (searchParams.IsFeatured.HasValue)
            query = query.Where(v => v.IsFeatured == searchParams.IsFeatured.Value);

        // Execute query and map to DTOs
        var vehicles = await query
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => MapToDto(v))
            .ToListAsync();

        return Ok(vehicles);
    }

    // ===== GET /api/vehicles/{id} =====
    // Get a single vehicle by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<VehicleDto>> GetVehicle(int id)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.Customer)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null)
        {
            _logger.LogWarning("Vehicle with ID {Id} not found", id);
            return NotFound(new { message = $"Vehicle with ID {id} not found" });
        }

        return Ok(MapToDto(vehicle));
    }

    // ===== GET /api/vehicles/vin/{vin} =====
    // Get a vehicle by VIN (common in automotive industry)
    [HttpGet("vin/{vin}")]
    public async Task<ActionResult<VehicleDto>> GetVehicleByVin(string vin)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.Customer)
            .FirstOrDefaultAsync(v => v.VIN.ToLower() == vin.ToLower());

        if (vehicle == null)
        {
            return NotFound(new { message = $"Vehicle with VIN {vin} not found" });
        }

        return Ok(MapToDto(vehicle));
    }

    // ===== POST /api/vehicles =====
    // Create a new vehicle
    [HttpPost]
    public async Task<ActionResult<VehicleDto>> CreateVehicle(CreateVehicleDto dto)
    {
        // Check for duplicate VIN
        if (await _context.Vehicles.AnyAsync(v => v.VIN == dto.VIN))
        {
            return Conflict(new { message = $"Vehicle with VIN {dto.VIN} already exists" });
        }

        // Map DTO to entity
        var vehicle = new Vehicle
        {
            VIN = dto.VIN,
            Make = dto.Make,
            Model = dto.Model,
            Year = dto.Year,
            Color = dto.Color,
            VehicleType = dto.VehicleType,
            MSRP = dto.MSRP,
            SellingPrice = dto.SellingPrice,
            DealerCost = dto.DealerCost,
            StockNumber = dto.StockNumber,
            Description = dto.Description,
            IsNew = dto.IsNew,
            IsFeatured = dto.IsFeatured,
            Mileage = dto.Mileage,
            Status = VehicleStatus.InStock,
            DateReceived = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created vehicle: {Make} {Model} ({VIN})", 
            vehicle.Make, vehicle.Model, vehicle.VIN);

        // Return 201 Created with the location header
        return CreatedAtAction(
            nameof(GetVehicle), 
            new { id = vehicle.Id }, 
            MapToDto(vehicle));
    }

    // ===== PUT /api/vehicles/{id} =====
    // Update an existing vehicle
    [HttpPut("{id}")]
    public async Task<ActionResult<VehicleDto>> UpdateVehicle(int id, UpdateVehicleDto dto)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);

        if (vehicle == null)
        {
            return NotFound(new { message = $"Vehicle with ID {id} not found" });
        }

        // Only update fields that were provided (not null)
        // CONCEPT: This is a "PATCH-like" update pattern
        if (dto.Color != null) vehicle.Color = dto.Color;
        if (dto.SellingPrice.HasValue) vehicle.SellingPrice = dto.SellingPrice.Value;
        if (dto.DealerCost.HasValue) vehicle.DealerCost = dto.DealerCost.Value;
        if (dto.Description != null) vehicle.Description = dto.Description;
        if (dto.IsFeatured.HasValue) vehicle.IsFeatured = dto.IsFeatured.Value;
        if (dto.Mileage.HasValue) vehicle.Mileage = dto.Mileage.Value;
        if (dto.CustomerId.HasValue) vehicle.CustomerId = dto.CustomerId.Value;
        
        if (!string.IsNullOrEmpty(dto.Status))
        {
            if (Enum.TryParse<VehicleStatus>(dto.Status, true, out var status))
            {
                vehicle.Status = status;
                
                // Auto-set DateSold when status changes to Sold
                if (status == VehicleStatus.Sold && !vehicle.DateSold.HasValue)
                {
                    vehicle.DateSold = DateTime.UtcNow;
                }
            }
        }

        vehicle.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated vehicle ID {Id}", id);

        return Ok(MapToDto(vehicle));
    }

    // ===== DELETE /api/vehicles/{id} =====
    // Delete a vehicle
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteVehicle(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);

        if (vehicle == null)
        {
            return NotFound(new { message = $"Vehicle with ID {id} not found" });
        }

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted vehicle ID {Id} ({VIN})", id, vehicle.VIN);

        return NoContent();  // 204 No Content - standard for successful DELETE
    }

    // ===== GET /api/vehicles/featured =====
    // Get featured vehicles (for website homepage)
    [HttpGet("featured")]
    public async Task<ActionResult<IEnumerable<VehicleSummaryDto>>> GetFeaturedVehicles()
    {
        var vehicles = await _context.Vehicles
            .Where(v => v.IsFeatured && v.Status == VehicleStatus.InStock)
            .OrderByDescending(v => v.CreatedAt)
            .Take(10)
            .Select(v => new VehicleSummaryDto(
                v.Id,
                v.Make,
                v.Model,
                v.Year,
                v.SellingPrice,
                v.Status.ToString(),
                v.IsNew
            ))
            .ToListAsync();

        return Ok(vehicles);
    }

    // ===== GET /api/vehicles/stats =====
    // Get inventory statistics (useful for dashboards)
    [HttpGet("stats")]
    public async Task<ActionResult> GetInventoryStats()
    {
        var stats = new
        {
            TotalVehicles = await _context.Vehicles.CountAsync(),
            InStock = await _context.Vehicles.CountAsync(v => v.Status == VehicleStatus.InStock),
            OnOrder = await _context.Vehicles.CountAsync(v => v.Status == VehicleStatus.OnOrder),
            Sold = await _context.Vehicles.CountAsync(v => v.Status == VehicleStatus.Sold),
            NewUnits = await _context.Vehicles.CountAsync(v => v.IsNew && v.Status == VehicleStatus.InStock),
            UsedUnits = await _context.Vehicles.CountAsync(v => !v.IsNew && v.Status == VehicleStatus.InStock),
            TotalValue = await _context.Vehicles
                .Where(v => v.Status == VehicleStatus.InStock)
                .SumAsync(v => v.SellingPrice),
            AveragePrice = await _context.Vehicles
                .Where(v => v.Status == VehicleStatus.InStock)
                .AverageAsync(v => (double?)v.SellingPrice) ?? 0
        };

        return Ok(stats);
    }

    // ===== Helper: Map Vehicle entity to VehicleDto =====
    private static VehicleDto MapToDto(Vehicle v)
    {
        return new VehicleDto(
            v.Id,
            v.VIN,
            v.Make,
            v.Model,
            v.Year,
            v.Color,
            v.VehicleType,
            v.MSRP,
            v.SellingPrice,
            v.Status.ToString(),
            v.StockNumber,
            v.Description,
            v.IsNew,
            v.IsFeatured,
            v.Mileage,
            v.DateReceived,
            v.Customer != null 
                ? new CustomerSummaryDto(
                    v.Customer.Id,
                    v.Customer.FullName,
                    v.Customer.Email,
                    v.Customer.Phone)
                : null
        );
    }
}
