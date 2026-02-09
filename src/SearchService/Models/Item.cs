using MongoDB.Entities; // Import for MongoDB.Entities data access library

namespace SearchService; // Defines the namespace for search service models

/// <summary>
/// Represents an auction item stored in MongoDB.
/// </summary>
public class Item : Entity // Inherits from Entity to include MongoDB ObjectId support
{
    public int ReservePrice { get; set; } // The minimum price at which the item will be sold
    public string Seller { get; set; } // The username of the person selling the item
    public string Winner { get; set; } // The username of the person who won the auction
    public int SoldAmount { get; set; } // The final amount for which the item was sold
    public int CurrentHighBid { get; set; } // The highest bid currently placed on the item
    public DateTime CreatedAt { get; set; } // The timestamp when the item record was created
    public DateTime UpdatedAt { get; set; } // The timestamp when the item record was last updated
    public DateTime AuctionEnd { get; set; } // The timestamp when the auction for this item concludes
    public string Status { get; set; } // The current status of the auction (e.g., Live, Finished)
    public string Make { get; set; } // The manufacturer of the vehicle
    public string Model { get; set; } // The specific model name of the vehicle
    public int Year { get; set; } // The manufacturing year of the vehicle
    public string Color { get; set; } // The color of the vehicle
    public int Mileage { get; set; } // The total distance traveled by the vehicle
    public string ImageUrl { get; set; } // The URL of the primary image for the vehicle
}
