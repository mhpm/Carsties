namespace SearchService; // Defines the namespace for search service request helpers

/// <summary>
/// Parameters used to filter and paginate search requests.
/// </summary>
public class SearchParams // Class to encapsulate query parameters for searching
{
    public string SearchTerm { get; set; } // The text string to search for across item fields
    public int PageNumber { get; set; } = 1; // The current page being requested (defaults to 1)
    public int PageSize { get; set; } = 12; // The number of items to include in one page (defaults to 12)
    public string OrderBy { get; set; } // The field and direction used for sorting results
    public string FilterBy { get; set; } // The status or category used to filter results
    public string Winner { get; set; } // Filters items won by a specific user
    public string Seller { get; set; } // Filters items sold by a specific user
}
