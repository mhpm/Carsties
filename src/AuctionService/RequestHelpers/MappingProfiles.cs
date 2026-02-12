using AutoMapper; // Import AutoMapper for object-to-object mapping definitions
using AuctionService.Entities; // Import internal entities
using AuctionService.DTOs; // Import data transfer objects
using Contracts; // Import shared communication contracts

namespace AuctionService.RequestHelpers; // Define the namespace for helper classes

/// <summary>
/// Configures mapping profiles for the Auction Service to transform between entities, DTOs, and contracts.
/// </summary>
public class MappingProfiles : Profile // Inherit from the AutoMapper Profile class
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MappingProfiles"/> class and defines mapping rules.
    /// </summary>
    public MappingProfiles() // Constructor for defining mapping configurations
    {
        CreateMap<Auction, AuctionDto>().IncludeMembers(x => x.Item); // Map Auction entity to DTO and include members from the navigation property Item
        
        CreateMap<Item, AuctionDto>(); // Map internal Item entity fields to corresponding AuctionDto fields

        CreateMap<CreateAuctionDto, Auction>() // Define mapping from CreateAuctionDto used in requests to the Auction entity
            .ForMember(d => d.Item, opt => opt.MapFrom(s => s)); // Map the source DTO properties directly to the nested Item property in Auction
        
        CreateMap<CreateAuctionDto, Item>(); // Define mapping from CreateAuctionDto properties to the internal Item entity fields

        CreateMap<AuctionDto, AuctionCreated>(); // Define mapping from the API response DTO to the AuctionCreated event contract
    }
} // Close the MappingProfiles class definition
