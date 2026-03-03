namespace ECWebApi.Repositories.Models.Category;

/// <summary>
/// Minimal category response containing only ID and name.
/// </summary>
public class CategoryListResponse
{
    /// <summary>
    /// Gets or sets the category ID.
    /// </summary>
    public long CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the category name.
    /// </summary>
    public string? CategoryName { get; set; }
}
