using ECWebApi.Repositories.Models.Product;

namespace ECWebApi.Repositories.Models.Category;

/// <summary>
/// Category with products response model.
/// </summary>
public class CategoryWithProductsResponse
{
    /// <summary>
    /// Category ID.
    /// </summary>
    public long CategoryId { get; set; }

    /// <summary>
    /// Category name.
    /// </summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>
    /// List of products in this category.
    /// </summary>
    public List<ProductResponse> Products { get; set; } = new();
}
