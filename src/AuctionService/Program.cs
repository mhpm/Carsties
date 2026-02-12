using Microsoft.EntityFrameworkCore; // Import Entity Framework Core for database operations
using AuctionService.Data; // Import the database context namespace
using MassTransit; // Import MassTransit for service bus implementation

var builder = WebApplication.CreateBuilder(args); // Create the web application builder

// Add services to the container.
builder.Services.AddOpenApi(); // Register OpenAPI/Swagger services
builder.Services.AddControllers(); // Register controller services

builder.Services.AddDbContext<AuctionDbContext>(options => // Configure the database context with PostgreSQL
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")); // Set Npgsql as the database provider
});

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies()); // Register AutoMapper and scan for mapping profiles

builder.Services.AddAuthorization(); // Register authorization services to prevent crashes if middleware is added

builder.Services.AddMassTransit(x => // Configure MassTransit for the service bus
{
    x.AddEntityFrameworkOutbox<AuctionDbContext>(o =>
    {
        o.QueryDelay = TimeSpan.FromSeconds(10);
        o.UsePostgres();
        o.UseBusOutbox();
    });

    x.UsingRabbitMq((context, cfg) => // Use RabbitMQ as the transport mechanism
    {
        cfg.ConfigureEndpoints(context); // Automatically configure endpoints
    });
});

var app = builder.Build(); // Build the web application

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) // Check if the application is running in the development environment
{
    app.MapOpenApi(); // Map the OpenAPI/Swagger endpoints
}

app.UseAuthorization(); // Add authorization middleware to the pipeline

app.MapControllers(); // Map controller endpoints for incoming requests

app.UseHttpsRedirection(); // Add middleware to redirect HTTP requests to HTTPS

try // Define a try block for database initialization
{
    await DbInitializer.InitDb(app); // Call the database initializer helper method
}
catch (Exception e) // Catch any exceptions that occur during initialization
{
    Console.WriteLine(e); // Output the exception details to the console
}

app.Run(); // Run the application and start listening for incoming traffic
