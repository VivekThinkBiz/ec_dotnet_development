using ECWebApi.Repositories.Models.Product;

namespace ECWebApi.Services.Interfaces;

/// <summary>
/// Service contract for product business operations.
/// </summary>
public interface IProductsService
{
    Task<List<ProductResponse>> GetProductsAsync();

    Task<ProductResponse?> GetProductByIdAsync(long productId);
}
