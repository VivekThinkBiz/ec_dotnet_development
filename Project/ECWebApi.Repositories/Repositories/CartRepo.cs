using ECWebApi.Entities;
using ECWebApi.Entities.Entities;
using ECWebApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECWebApi.Repositories.Repositories;

/// <summary>
/// Cart repository implementation.
/// </summary>
public class CartRepo : ICartRepo
{
    private readonly ECWebApiDbContext _dbContext;

    private const string CartStatus = "cart";

    public CartRepo(ECWebApiDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Customer?> GetCustomerByIdAsync(long customerId)
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == customerId);
    }

    public async Task<Order?> GetCartByCustomerIdAsync(long customerId)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(order => order.CustomerId == customerId && order.Status == CartStatus);
    }

    public async Task<Order> CreateCartAsync(long customerId)
    {
        var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

        var cart = new Order
        {
            CustomerId = customerId,
            Status = CartStatus,
            Currency = "JPY",
            TotalCents = 0,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.Orders.Add(cart);
        await _dbContext.SaveChangesAsync();

        return cart;
    }

    public async Task<OrderItem?> GetCartItemAsync(long orderId, long productId)
    {
        return await _dbContext.OrderItems
            .FirstOrDefaultAsync(item => item.OrderId == orderId && item.ProductId == productId);
    }

    public async Task<OrderItem> AddCartItemAsync(long orderId, long productId, int quantity, int unitPriceCents)
    {
        var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

        var orderItem = new OrderItem
        {
            OrderId = orderId,
            ProductId = productId,
            Quantity = quantity,
            UnitPriceCents = unitPriceCents,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.OrderItems.Add(orderItem);
        await _dbContext.SaveChangesAsync();

        return orderItem;
    }

    public async Task<OrderItem> UpdateCartItemAsync(OrderItem existingItem, int quantity)
    {
        existingItem.Quantity = quantity;
        existingItem.UpdatedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

        await _dbContext.SaveChangesAsync();

        return existingItem;
    }

    public async Task<Order?> GetCartWithItemsAsync(long orderId)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .Include(order => order.OrderItems)
                .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(order => order.Id == orderId);
    }
}
