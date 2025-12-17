using Microsoft.EntityFrameworkCore;
using PowersportsInventoryApi.Data;

// ============================================================================
// Program.cs - Application Entry Point
// 
// CONCEPT FOR WILLIAM: This is like your Express.js app.js/server.js file
// where you configure middleware, routes, and start the server.
// 
// Express equivalent:
//   const app = express();
//   app.use(express.json());
//   app.use('/api/vehicles', vehiclesRouter);
//   app.listen(3000);
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// ===== Configure Services (Dependency Injection Container) =====
// This is where you register all services that can be injected into controllers

// Add controllers (API endpoints)
builder.Services.AddControllers();

// Add Entity Framework with SQL Server
// For development, we'll use a local SQL Server instance
// Connection string comes from appsettings.json
builder.Services.AddDbContext<DealershipContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()  // Handle transient failures
    ));

// Add OpenAPI services (built-in support in .NET 10)
builder.Services.AddOpenApi();

// Add CORS (Cross-Origin Resource Sharing) - needed if you build a React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ===== Configure HTTP Request Pipeline (Middleware) =====
// Order matters here! Requests flow through middleware in order.

// Enable OpenAPI in development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Redirect HTTP to HTTPS
app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowAll");

// Enable authorization (we'll add auth later as a stretch goal)
app.UseAuthorization();

// Map controller routes
app.MapControllers();

// ===== Initialize Database =====
// Ensure database is created and migrations are applied
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DealershipContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        // This creates the database if it doesn't exist and applies any pending migrations
        // In production, you'd use proper migrations instead
        context.Database.EnsureCreated();
        logger.LogInformation("Database initialized successfully");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing the database");
    }
}

// ===== Start the Application =====
app.Run();
