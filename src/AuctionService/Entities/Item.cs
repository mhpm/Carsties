using System.ComponentModel.DataAnnotations.Schema; // Import schema for table mapping

namespace AuctionService.Entities; // Define the namespace for the entity

/// <summary>
/// Represents the Item entity associated with an Auction.
/// </summary>
[Table("Items")] // Specify the table name
public class Item // Definition of the Item class
{
    public Guid Id { get; set; } // The unique identifier for the item
    public string Make { get; set; } // The manufacturer of the vehicle
    public string Model { get; set; } // The specific model name of the vehicle
    public int Year { get; set; } // The manufacturing year of the vehicle
    public string Color { get; set; } // The color of the vehicle
    public int Mileage { get; set; } // The total distance traveled by the vehicle
    public string ImageUrl { get; set; } // The URL of the primary image for the vehicle

    public Auction Auction { get; set; } // Reference to the Auction this item belongs to
    public Guid AuctionId { get; set; } // Foreign key to the Auction table
}
