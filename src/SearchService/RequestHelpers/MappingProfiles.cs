using AutoMapper; // Import the AutoMapper namespace for object mapping capabilities
using Contracts; // Import the Contracts namespace for shared data contracts

namespace SearchService; // Declare the namespace for the Search Service application

/// <summary>
/// Configures the AutoMapper profiles used within the Search Service to transform between contracts and entities.
/// </summary>
public class MappingProfiles : Profile // Inherit from the AutoMapper Profile base class
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MappingProfiles"/> class and defines mapping rules.
    /// </summary>
    public MappingProfiles() // Constructor for defining mapping configurations
    {
        CreateMap<AuctionCreated, Item>(); // Map AuctionCreated event messages to Search Service Item entities
    }
}