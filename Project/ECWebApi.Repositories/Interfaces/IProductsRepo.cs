using ECWebApi.Entities.Entities;

namespace ECWebApi.Repositories.Interfaces;

/// <summary>
/// Repository contract for product data access.
/// </summary>
public interface IProductsRepo
{
    Task<List<Product>> GetProductsAsync();

    Task<Product?> GetProductByIdAsync(long productId);
}
