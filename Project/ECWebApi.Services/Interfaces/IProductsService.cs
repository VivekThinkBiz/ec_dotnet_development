using ECWebApi.Repositories.Models.Product;
using ECWebApi.Repositories.Models.Category;
using ECWebApi.Repositories.Models.Common;

namespace ECWebApi.Services.Interfaces;

/// <summary>
/// Service contract for product business operations.
/// </summary>
public interface IProductsService
{
    Task<List<ProductResponse>> GetProductsAsync();

    Task<ProductResponse?> GetProductByIdAsync(long productId);

    /// <summary>
    /// Retrieves categories with their associated products and images, with pagination.
    /// </summary>
    /// <param name="categoryId">Optional category ID to filter by specific category</param>
    /// <param name="pageNumber">Page number (1-based)</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>Tuple containing category list and pagination metadata</returns>
    Task<(List<CategoryWithProductsResponse> data, PaginationMetadata pagination)> GetCategoriesWithProductsAndImagesAsync(long? categoryId, int pageNumber, int pageSize);

    /// <summary>
    /// Retrieves product details with images by product ID.
    /// </summary>
    /// <param name="productId">The product ID</param>
    /// <returns>Product details with images or null if not found</returns>
    Task<ProductResponse?> GetProductDetailsAsync(long productId);

    /// <summary>
    /// Retrieves a lightweight list of all active categories.
    /// </summary>
    /// <returns>List of categories with minimal data (ID and name only)</returns>
    Task<List<CategoryListResponse>> GetCategoryListAsync();
}
