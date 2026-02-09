using Microsoft.AspNetCore.Mvc; // Import for ASP.NET Core MVC framework components
using MongoDB.Entities; // Import for MongoDB.Entities data access library

namespace SearchService; // Defines the namespace for search service controllers

/// <summary>
/// Controller acting as the entry point for search-related operations.
/// Manages HTTP requests for searching items in the database.
/// </summary>
[ApiController] // Marks the class as an API controller with automatic model validation
[Route("api/[controller]")] // Defines the base route for the controller as 'api/search'
public class SearchController : ControllerBase // Inherits from ControllerBase to handle HTTP requests
{
    /// <summary>
    /// Searches for items based on a search term, with pagination support.
    /// </summary>
    /// <param name="searchParams">The search, sort, and filter parameters.</param>
    /// <returns>A list of items matching the search criteria, accompanied by pagination metadata.</returns>
    [HttpGet] // Specifies that this method handles HTTP GET requests
    public async Task<ActionResult<List<Item>>> SearchItems([FromQuery] SearchParams searchParams) // Defines the search operation with parameters from query string
    {
        var query = DB.PagedSearch<Item, Item>(); // Starts a new paged search query for the 'Item' collection

        if (!string.IsNullOrEmpty(searchParams.SearchTerm)) // Checks if a search term has been provided by the client
        {
            query.Match(Search.Full, searchParams.SearchTerm).SortByTextScore(); // Performs full-text search match and sorts by relevance score
        }

        query = searchParams.OrderBy switch // Applies sorting based on the requested parameter
        {
            "make" => query.Sort(x => x.Ascending(x => x.Make)), // Sorts ascending by car manufacturer
            "newest" => query.Sort(x => x.Descending(x => x.CreatedAt)), // Sorts descending by record creation time
            _ => query.Sort(x => x.Ascending(x => x.AuctionEnd)) // Default sort: ascending by auction end time
        }; // Ends the sorting switch expression

        query = searchParams.FilterBy switch // Applies filtering based on the requested status or timeframe
        {
            "finished" => query.Match(x => x.AuctionEnd < DateTime.UtcNow), // Filters for auctions that have already ended
            "not-finished" => query.Match(x => x.AuctionEnd > DateTime.UtcNow), // Filters for auctions that are currently live
            "ending-soon" => query.Match(x => x.AuctionEnd < DateTime.UtcNow.AddDays(2) && x.AuctionEnd > DateTime.UtcNow), // Filters for live auctions ending within 48 hours
            _ => query.Match(x => x.AuctionEnd > DateTime.UtcNow) // Default filter: currently active auctions
        }; // Ends the filtering switch expression

        if (!string.IsNullOrEmpty(searchParams.Seller)) // Checks if a seller filter was provided
        {
            query.Match(x => x.Seller == searchParams.Seller); // Filters for items being sold by the specified user
        } // Ends seller filter check

        if (!string.IsNullOrEmpty(searchParams.Winner)) // Checks if a winner filter was provided
        {
            query.Match(x => x.Winner == searchParams.Winner); // Filters for items won by the specified user
        } // Ends winner filter check

        query.PageNumber(searchParams.PageNumber); // Configures the current page index for the result set
        query.PageSize(searchParams.PageSize); // Configures the number of records to return on the current page

        var result = await query.ExecuteAsync(); // Asynchronously executes the search query against MongoDB

        return Ok(new // Returns an HTTP 200 OK response with the search results and pagination data
        {
            items = result.Results, // The actual list of items found for the current page
            pageCount = result.PageCount, // The total number of pages available for the given query
            totalCount = result.TotalCount // The total number of items matching the query in the database
        }); // Returns result with items and pagination info
    } // Ends SearchItems method
} // Ends SearchController class