using Microsoft.AspNetCore.Mvc; // Import MVC components
using AuctionService.Data; // Import database context
using AutoMapper; // Import AutoMapper
using AuctionService.DTOs; // Import DTOs
using AuctionService.Entities; // Import Entities
using Microsoft.EntityFrameworkCore; // Import Entity Framework Core
using MassTransit; // Import MassTransit for service bus messaging
using Contracts; // Import shared contracts for event messaging

namespace AuctionService.Controllers; // Define the namespace for the controller

[ApiController] // Mark the class as an API controller
[Route("api/auctions")] // Define the base route for the controller
public class AuctionsController : ControllerBase // Inherit from ControllerBase
{
    private readonly AuctionDbContext _context; // Private field for the database context
    private readonly IMapper _mapper; // Private field for AutoMapper
    private readonly IPublishEndpoint _publishEndpoint; // Private field for the MassTransit publish endpoint

    /// <summary>
    /// Initializes a new instance of the <see cref="AuctionsController"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="mapper">The AutoMapper instance.</param>
    /// <param name="publishEndpoint">The publish endpoint for events.</param>
    public AuctionsController(AuctionDbContext context, IMapper mapper, IPublishEndpoint publishEndpoint) // Constructor for dependency injection
    {
        _context = context; // Assign the injected context
        _mapper = mapper; // Assign the injected mapper
        _publishEndpoint = publishEndpoint; // Assign the injected publish endpoint
    }

    [HttpGet] // Handle HTTP GET requests
    public async Task<ActionResult<List<AuctionDto>>> GetAuctions(string? date) // Method to retrieve all auctions
    {
        var query = _context.Auctions.OrderBy(x => x.Item.Make).AsQueryable(); // Create a query to get auctions ordered by car make

        if (!string.IsNullOrEmpty(date)) // Check if the date parameter is provided for filtering
        {
            query = query.Where(x => x.UpdatedAt.CompareTo(DateTime.Parse(date).ToUniversalTime()) > 0); // Filter by update date
        }

        return await _mapper.ProjectTo<AuctionDto>(query).ToListAsync(); // Project the entities to DTOs and return as a list
    }

    [HttpGet("{id}")] // Handle HTTP GET requests with an ID parameter
    public async Task<ActionResult<AuctionDto>> GetAuctionById(Guid id) // Method to retrieve a single auction by its ID
    {
        var auction = await _context.Auctions // Start a query on the Auctions table
            .Include(x => x.Item) // Include the associated Item entity
            .FirstOrDefaultAsync(x => x.Id == id); // Find the first auction that matches the ID

        if (auction == null) return NotFound(); // Return 404 if the auction is not found

        return _mapper.Map<AuctionDto>(auction); // Map the entity to a DTO and return it
    }

    [HttpPost] // Handle HTTP POST requests
    public async Task<ActionResult<AuctionDto>> CreateAuction(CreateAuctionDto auctionDto) // Method to create a new auction
    {
        var auction = _mapper.Map<Auction>(auctionDto); // Map the incoming DTO to an Auction entity
        
        auction.Seller = "test"; // Set a temporary seller name for demonstration

        _context.Auctions.Add(auction); // Add the new auction entity to the context

        var newAuction = _mapper.Map<AuctionDto>(auction); // Map the auction to a DTO for the response

        await _publishEndpoint.Publish(_mapper.Map<AuctionCreated>(newAuction)); // Publish the AuctionCreated event to the service bus

        var result = await _context.SaveChangesAsync() > 0; // Save the changes to the database asynchronously

        if (!result) return BadRequest("Could not save changes to the database"); // Return 400 if the database save fails

        return CreatedAtAction(nameof(GetAuctionById), new { auction.Id }, newAuction); // Return 201 Created with the location and data
    }
}
