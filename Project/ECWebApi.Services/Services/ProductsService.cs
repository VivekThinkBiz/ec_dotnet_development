using AutoMapper;
using ECWebApi.Repositories.Interfaces;
using ECWebApi.Repositories.Models.Product;
using ECWebApi.Services.Interfaces;
using ECWebApi.Services.Utility;

namespace ECWebApi.Services.Services;

/// <summary>
/// Product service implementation.
/// </summary>
public class ProductsService : IProductsService
{
    private readonly IProductsRepo _productsRepo;
    private readonly IMapper _mapper;

    public ProductsService(IProductsRepo productsRepo, IMapper mapper)
    {
        _productsRepo = productsRepo;
        _mapper = mapper;
    }

    public async Task<List<ProductResponse>> GetProductsAsync()
    {
        var products = await _productsRepo.GetProductsAsync();
        return _mapper.Map<List<ProductResponse>>(products);
    }

    public async Task<ProductResponse?> GetProductByIdAsync(long productId)
    {
        if (productId <= 0)
        {
            throw new ArgumentException(ServiceMessages.InvalidProductId);
        }

        var product = await _productsRepo.GetProductByIdAsync(productId);

        if (product is null)
        {
            return null;
        }

        return _mapper.Map<ProductResponse>(product);
    }
}
