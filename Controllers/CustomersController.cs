using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PowersportsInventoryApi.Data;
using PowersportsInventoryApi.DTOs;
using PowersportsInventoryApi.Models;

namespace PowersportsInventoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly DealershipContext _context;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(DealershipContext context, ILogger<CustomersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ===== GET /api/customers =====
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetCustomers(
        [FromQuery] string? search = null,
        [FromQuery] string? type = null)
    {
        var query = _context.Customers
            .Include(c => c.Vehicles)
            .AsQueryable();

        // Search by name or email
        if (!string.IsNullOrEmpty(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(c => 
                c.FirstName.ToLower().Contains(searchLower) ||
                c.LastName.ToLower().Contains(searchLower) ||
                (c.Email != null && c.Email.ToLower().Contains(searchLower)));
        }

        // Filter by customer type
        if (!string.IsNullOrEmpty(type) && Enum.TryParse<CustomerType>(type, true, out var customerType))
        {
            query = query.Where(c => c.Type == customerType);
        }

        var customers = await query
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Select(c => MapToDto(c))
            .ToListAsync();

        return Ok(customers);
    }

    // ===== GET /api/customers/{id} =====
    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Vehicles)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
        {
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        return Ok(MapToDto(customer));
    }

    // ===== POST /api/customers =====
    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer(CreateCustomerDto dto)
    {
        var customer = new Customer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            City = dto.City,
            State = dto.State,
            ZipCode = dto.ZipCode,
            Type = CustomerType.Prospect,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created customer: {Name}", customer.FullName);

        // Reload with vehicles collection
        await _context.Entry(customer).Collection(c => c.Vehicles).LoadAsync();

        return CreatedAtAction(
            nameof(GetCustomer),
            new { id = customer.Id },
            MapToDto(customer));
    }

    // ===== PUT /api/customers/{id} =====
    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerDto>> UpdateCustomer(int id, UpdateCustomerDto dto)
    {
        var customer = await _context.Customers
            .Include(c => c.Vehicles)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
        {
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        // Update only provided fields
        if (dto.FirstName != null) customer.FirstName = dto.FirstName;
        if (dto.LastName != null) customer.LastName = dto.LastName;
        if (dto.Email != null) customer.Email = dto.Email;
        if (dto.Phone != null) customer.Phone = dto.Phone;
        if (dto.Address != null) customer.Address = dto.Address;
        if (dto.City != null) customer.City = dto.City;
        if (dto.State != null) customer.State = dto.State;
        if (dto.ZipCode != null) customer.ZipCode = dto.ZipCode;
        
        if (!string.IsNullOrEmpty(dto.Type) && Enum.TryParse<CustomerType>(dto.Type, true, out var type))
        {
            customer.Type = type;
        }

        customer.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Updated customer ID {Id}", id);

        return Ok(MapToDto(customer));
    }

    // ===== DELETE /api/customers/{id} =====
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
        {
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted customer ID {Id}", id);

        return NoContent();
    }

    // ===== GET /api/customers/{id}/vehicles =====
    // Get all vehicles owned by a customer
    [HttpGet("{id}/vehicles")]
    public async Task<ActionResult<IEnumerable<VehicleSummaryDto>>> GetCustomerVehicles(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Vehicles)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
        {
            return NotFound(new { message = $"Customer with ID {id} not found" });
        }

        var vehicles = customer.Vehicles.Select(v => new VehicleSummaryDto(
            v.Id,
            v.Make,
            v.Model,
            v.Year,
            v.SellingPrice,
            v.Status.ToString(),
            v.IsNew
        ));

        return Ok(vehicles);
    }

    // ===== Helper: Map Customer to CustomerDto =====
    private static CustomerDto MapToDto(Customer c)
    {
        return new CustomerDto(
            c.Id,
            c.FirstName,
            c.LastName,
            c.FullName,
            c.Email,
            c.Phone,
            c.City,
            c.State,
            c.Type.ToString(),
            c.Vehicles.Select(v => new VehicleSummaryDto(
                v.Id,
                v.Make,
                v.Model,
                v.Year,
                v.SellingPrice,
                v.Status.ToString(),
                v.IsNew
            ))
        );
    }
}
