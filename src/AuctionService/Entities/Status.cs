namespace AuctionService.Entities; // Define the namespace for the enum

/// <summary>
/// Defines the possible statuses for an auction.
/// </summary>
public enum Status // Definition of the Status enum
{
    Live, // The auction is currently active
    Finished, // The auction has concluded
    ReserveNotMet // The auction ended without meeting the reserve price
}
