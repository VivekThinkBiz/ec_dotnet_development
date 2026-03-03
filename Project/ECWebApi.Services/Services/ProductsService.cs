using AutoMapper;
using ECWebApi.Repositories.Interfaces;
using ECWebApi.Repositories.Models.Product;
using ECWebApi.Repositories.Models.Category;
using ECWebApi.Repositories.Models.Common;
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

    public async Task<(List<CategoryWithProductsResponse> data, PaginationMetadata pagination)> GetCategoriesWithProductsAndImagesAsync(long? categoryId, int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
            pageNumber = 1;
        if (pageSize < 1)
            pageSize = 10;

        var (categories, totalCount) = await _productsRepo.GetCategoriesWithProductsAndImagesAsync(categoryId, pageNumber, pageSize);

        var data = _mapper.Map<List<CategoryWithProductsResponse>>(categories);

        var pagination = new PaginationMetadata
        {
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            CurrentPage = pageNumber,
            PageSize = pageSize,
            HasNextPage = pageNumber < (int)Math.Ceiling(totalCount / (double)pageSize),
            HasPreviousPage = pageNumber > 1
        };

        return (data, pagination);
    }

    public async Task<ProductResponse?> GetProductDetailsAsync(long productId)
    {
        if (productId <= 0)
        {
            throw new ArgumentException(ServiceMessages.InvalidProductId);
        }

        var product = await _productsRepo.GetProductWithImagesAsync(productId);

        if (product is null)
        {
            return null;
        }

        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<List<CategoryListResponse>> GetCategoryListAsync()
    {
        var categories = await _productsRepo.GetCategoriesAsync();
        return _mapper.Map<List<CategoryListResponse>>(categories);
    }
}
