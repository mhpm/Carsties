namespace SearchService; // Define the namespace for the search service

using MassTransit; // Import MassTransit for message queue interactions
using Contracts; // Import shared data contracts
using AutoMapper; // Import AutoMapper for object mapping
using MongoDB.Entities; // Import MongoDB.Entities for database operations

/// <summary>
/// A consumer class handles the AuctionCreated message from the message bus.
/// </summary>
public class AuctionCreatedConsumer : IConsumer<AuctionCreated> // Implement the IConsumer interface for AuctionCreated messages
{
    private readonly IMapper _mapper; // Private field to hold the AutoMapper instance

    /// <summary>
    /// Initializes a new instance of the <see cref="AuctionCreatedConsumer"/> class.
    /// </summary>
    /// <param name="mapper">The AutoMapper instance to use for object mapping.</param>
    public AuctionCreatedConsumer(IMapper mapper) // Constructor that injects the IMapper dependency
    {
        _mapper = mapper; // Assign the injected mapper to the private field
    }

    /// <summary>
    /// Consumes the <see cref="AuctionCreated"/> message and saves the item to the search database.
    /// </summary>
    /// <param name="context">The context containing the message to consume.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task Consume(ConsumeContext<AuctionCreated> context) // Method to process the consumed message asynchronously
    {
        Console.WriteLine("--> Consuming auction created: " + context.Message.Id); // Log the ID of the auction being consumed
        
        var item = _mapper.Map<Item>(context.Message); // Map the message data to an Item entity object
        
        await item.SaveAsync(); // Save the newly created item to the MongoDB database
    }
}
