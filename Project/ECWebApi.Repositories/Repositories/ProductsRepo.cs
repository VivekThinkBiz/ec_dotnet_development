using ECWebApi.Entities;
using ECWebApi.Entities.Entities;
using ECWebApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECWebApi.Repositories.Repositories;

/// <summary>
/// Product repository implementation.
/// </summary>
public class ProductsRepo : IProductsRepo
{
    private readonly ECWebApiDbContext _dbContext;

    public ProductsRepo(ECWebApiDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await _dbContext.Products
            .AsNoTracking()
            .OrderBy(item => item.Id)
            .ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(long productId)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == productId);
    }

    public async Task<(List<Category> categories, int totalCount)> GetCategoriesWithProductsAndImagesAsync(long? categoryId, int pageNumber, int pageSize)
    {
        var query = _dbContext.Categories
            .Where(c => c.IsActive)
            .AsNoTracking();

        if (categoryId.HasValue)
        {
            query = query.Where(c => c.Id == categoryId.Value);
        }
        else
        {
            query = query.OrderBy(c => c.Position);
        }

        var totalCount = await query.CountAsync();

        var categories = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Include(c => c.ProductCategories)
                .ThenInclude(pc => pc.Product)
                    .ThenInclude(p => p.ProductImages.OrderBy(pimg => pimg.SortOrder))
            .ToListAsync();

        return (categories, totalCount);
    }

    public async Task<Product?> GetProductWithImagesAsync(long productId)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Include(p => p.ProductImages.OrderBy(pimg => pimg.SortOrder))
            .FirstOrDefaultAsync(p => p.Id == productId);
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _dbContext.Categories
            .Where(c => c.IsActive)
            .AsNoTracking()
            .OrderBy(c => c.Position)
            .ToListAsync();
    }}