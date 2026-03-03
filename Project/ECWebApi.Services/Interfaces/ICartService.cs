using ECWebApi.Repositories.Models.Cart;

namespace ECWebApi.Services.Interfaces;

/// <summary>
/// Service contract for cart business operations.
/// </summary>
public interface ICartService
{
    Task<CartResponse> AddToCartAsync(AddToCartRequest request);
}
