namespace ECWebApi.Repositories.Models.Common;

/// <summary>
/// Pagination metadata for paginated responses.
/// </summary>
public class PaginationMetadata
{
    /// <summary>
    /// Total count of items available.
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Total number of pages.
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// Current page number (1-based).
    /// </summary>
    public int CurrentPage { get; set; }

    /// <summary>
    /// Items per page.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Indicates if there is a next page.
    /// </summary>
    public bool HasNextPage { get; set; }

    /// <summary>
    /// Indicates if there is a previous page.
    /// </summary>
    public bool HasPreviousPage { get; set; }
}
