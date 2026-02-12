using System.ComponentModel.DataAnnotations; // Import data annotations for validation
namespace AuctionService.DTOs; // Define the namespace for the DTO
/// <summary>
/// Data transfer object used for creating a new auction.
/// </summary>
public class CreateAuctionDto // Definition of the CreateAuctionDto class
{ // Open the class definition
    [Required] // Mark the property as required
    public string Make { get; set; } // The manufacturer of the vehicle
    [Required] // Mark the property as required
    public string Model { get; set; } // The specific model name of the vehicle
    [Required] // Mark the property as required
    public int Year { get; set; } // The manufacturing year of the vehicle
    [Required] // Mark the property as required
    public string Color { get; set; } // The color of the vehicle
    [Required] // Mark the property as required
    public int Mileage { get; set; } // The total distance traveled by the vehicle
    [Required] // Mark the property as required
    public string ImageUrl { get; set; } // The URL of the primary image for the vehicle
    [Required] // Mark the property as required
    public int ReservePrice { get; set; } // The minimum price at which the item will be sold
    [Required] // Mark the property as required
    public DateTime AuctionEnd { get; set; } // The timestamp when the auction for this item concludes
} // Close the class definition
