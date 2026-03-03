using ECWebApi.Entities.Entities;

namespace ECWebApi.Repositories.Interfaces;

/// <summary>
/// Repository contract for product data access.
/// </summary>
public interface IProductsRepo
{
    Task<List<Product>> GetProductsAsync();

    Task<Product?> GetProductByIdAsync(long productId);

    /// <summary>
    /// Retrieves categories with their associated products and images, with pagination.
    /// </summary>
    /// <param name="categoryId">Optional category ID to filter by specific category</param>
    /// <param name="pageNumber">Page number (1-based)</param>
    /// <param name="pageSize">Items per page</param>
    /// <returns>Tuple containing category list and total count</returns>
    Task<(List<Category> categories, int totalCount)> GetCategoriesWithProductsAndImagesAsync(long? categoryId, int pageNumber, int pageSize);

    /// <summary>
    /// Retrieves a single product with its images by product ID.
    /// </summary>
    /// <param name="productId">The product ID</param>
    /// <returns>Product with images or null if not found</returns>
    Task<Product?> GetProductWithImagesAsync(long productId);

    /// <summary>
    /// Retrieves all active categories ordered by position.
    /// </summary>
    /// <returns>List of all active categories</returns>
    Task<List<Category>> GetCategoriesAsync();
}