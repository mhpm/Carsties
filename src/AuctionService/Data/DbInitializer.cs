using Microsoft.EntityFrameworkCore; // Import Entity Framework Core
using AuctionService.Entities; // Import Entities

namespace AuctionService.Data; // Define the namespace for the data layer

/// <summary>
/// Provides functionality for initializing the database and seeding it with initial data for the Auction Service.
/// </summary>
public class DbInitializer
{
    /// <summary>
    /// Initializes the database by applying any pending migrations and seeding initial data if the database is empty.
    /// </summary>
    /// <param name="app">The WebApplication instance to access services.</param>
    public static async Task InitDb(WebApplication app)
    {
        using var scope = app.Services.CreateScope(); // Create a scope for service resolution
        
        var context = scope.ServiceProvider.GetRequiredService<AuctionDbContext>(); // Resolve the database context
        
        Console.WriteLine("--> Testing DB Connection..."); // Log connection test
        
        await context.Database.EnsureCreatedAsync(); // Ensure the database schema is created based on the current model

        if (await context.Auctions.AnyAsync()) 
        {
            Console.WriteLine("--> Database already contains data. Skipping seed."); // Log skip
            return; 
        }

        Console.WriteLine("--> Seeding data..."); // Log start of seeding

        var auctions = new List<Auction>() 
        {
            new Auction
            {
                Id = Guid.Parse("afbee524-5972-4075-8800-7d1f9d7b0a0c"),
                Seller = "bob",
                Status = Status.Live,
                ReservePrice = 20000,
                AuctionEnd = DateTime.UtcNow.AddDays(10),
                Item = new Item
                {
                    Make = "Ford",
                    Model = "GT",
                    Color = "White",
                    Mileage = 50000,
                    Year = 2020,
                    ImageUrl = "https://cdn.pixabay.com/photo/2016/05/06/16/32/car-1376190_960_720.jpg"
                }
            },
            new Auction
            {
                Id = Guid.Parse("c8c3ec17-01bf-49db-82aa-1ef80b833a9f"),
                Seller = "alice",
                Status = Status.Live,
                ReservePrice = 90000,
                AuctionEnd = DateTime.UtcNow.AddDays(5),
                Item = new Item
                {
                    Make = "Bugatti",
                    Model = "Veyron",
                    Color = "Black",
                    Mileage = 10000,
                    Year = 2015,
                    ImageUrl = "https://cdn.pixabay.com/photo/2012/05/29/00/43/car-49278_960_720.jpg"
                }
            }
        };

        context.Auctions.AddRange(auctions); // Add the list of auctions to the database set
        
        var result = await context.SaveChangesAsync(); // Save the changes to the database and get the number of affected rows
        
        Console.WriteLine($"--> Seeded {result} rows successfully."); // Log results
    }
}
