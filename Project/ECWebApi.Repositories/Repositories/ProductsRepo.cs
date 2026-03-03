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
}
