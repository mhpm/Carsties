using System.Text.Json;
using MongoDB.Driver;
using MongoDB.Entities;

namespace SearchService;

/// <summary>
/// Provides functionality for initializing the database and seeding it with initial data.
/// </summary>
public class DbInitializer
{
    /// <summary>
    /// Initializes the database connection, creates indexes, and seeds the database if no data exists.
    /// </summary>
    /// <param name="app">The WebApplication instance to access configuration.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task InitDb(WebApplication app)
    {
        // Initialize the MongoDB connection using the connection string from configuration
        await DB.InitAsync("SearchDB", MongoClientSettings
            .FromConnectionString(app.Configuration.GetConnectionString("MongoDbConnection")));

        // Create a text index on specific fields to support text search functionality
        await DB.Index<Item>()
            .Key(x => x.Make, KeyType.Text)
            .Key(x => x.Model, KeyType.Text)
            .Key(x => x.Color, KeyType.Text)
            .CreateAsync();

        var count = await DB.CountAsync<Item>();

        using var scope = app.Services.CreateScope();

        var httpClient = scope.ServiceProvider.GetRequiredService<AuctionSvcHttpClient>();

        var items = await httpClient.GetItemsForSearchDb();

        Console.WriteLine(items.Count + " items returned from the auction service");

        if (items.Count > 0) await DB.SaveAsync(items);
    }
}
