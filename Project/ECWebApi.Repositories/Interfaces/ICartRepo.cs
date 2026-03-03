using ECWebApi.Entities.Entities;

namespace ECWebApi.Repositories.Interfaces;

/// <summary>
/// Repository contract for cart data access.
/// </summary>
public interface ICartRepo
{
    Task<Customer?> GetCustomerByIdAsync(long customerId);

    Task<Order?> GetCartByCustomerIdAsync(long customerId);

    Task<Order> CreateCartAsync(long customerId);

    Task<OrderItem?> GetCartItemAsync(long orderId, long productId);

    Task<OrderItem> AddCartItemAsync(long orderId, long productId, int quantity, int unitPriceCents);

    Task<OrderItem> UpdateCartItemAsync(OrderItem existingItem, int quantity);

    Task<Order?> GetCartWithItemsAsync(long orderId);
}
