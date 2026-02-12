using System.ComponentModel.DataAnnotations.Schema; // Import schema for table mapping

namespace AuctionService.Entities; // Define the namespace for the entity

/// <summary>
/// Represents the Auction entity for the database.
/// </summary>
[Table("Auctions")] // Specify the table name
public class Auction // Definition of the Auction class
{
    public Guid Id { get; set; } // The unique identifier for the auction
    public int ReservePrice { get; set; } = 0; // The minimum price at which the item will be sold
    public string Seller { get; set; } // The username of the person selling the item
    public string Winner { get; set; } // The username of the person who won the auction
    public int SoldAmount { get; set; } // The final amount for which the item was sold
    public int CurrentHighBid { get; set; } // The highest bid currently placed on the item
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // The timestamp when the record was created
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow; // The timestamp when the record was last updated
    public DateTime AuctionEnd { get; set; } // The timestamp when the auction for this item concludes
    public Status Status { get; set; } // The current status of the auction (e.g., Live, Finished)
    public Item Item { get; set; } // Navigation property for the Item associated with the auction
}
