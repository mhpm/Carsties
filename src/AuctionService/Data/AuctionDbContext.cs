using Microsoft.EntityFrameworkCore; // Import Entity Framework Core
using AuctionService.Entities; // Import Entities namespace
using MassTransit;

namespace AuctionService.Data; // Define the namespace for the database context

/// <summary>
/// Represents the database context for the Auction Service.
/// </summary>
public class AuctionDbContext : DbContext // Inherit from DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AuctionDbContext"/> class.
    /// </summary>
    /// <param name="options">The options to be used by the context.</param>
    public AuctionDbContext(DbContextOptions options) : base(options) // Constructor to pass options to the base class
    {
    }

    /// <summary>
    /// Gets or sets the set of auctions in the database.
    /// </summary>
    public DbSet<Auction> Auctions { get; set; } // Define the Auctions table

    protected override void OnModelCreating(ModelBuilder modelBuilder) // Override the OnModelCreating method
    {
        base.OnModelCreating(modelBuilder); // Call the base class method

        modelBuilder.AddInboxStateEntity(); // Add the inbox state entity
        modelBuilder.AddOutboxMessageEntity(); // Add the outbox message entity
        modelBuilder.AddOutboxStateEntity(); // Add the outbox state entity
    }
}
