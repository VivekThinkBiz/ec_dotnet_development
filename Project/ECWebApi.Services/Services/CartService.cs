using ECWebApi.Entities.Entities;
using ECWebApi.Repositories.Interfaces;
using ECWebApi.Repositories.Models.Cart;
using ECWebApi.Services.Interfaces;
using ECWebApi.Services.Utility;

namespace ECWebApi.Services.Services;

/// <summary>
/// Cart service implementation.
/// </summary>
public class CartService : ICartService
{
    private readonly ICartRepo _cartRepo;
    private readonly IProductsRepo _productsRepo;

    public CartService(ICartRepo cartRepo, IProductsRepo productsRepo)
    {
        _cartRepo = cartRepo;
        _productsRepo = productsRepo;
    }

    public async Task<CartResponse> AddToCartAsync(AddToCartRequest request)
    {
        if (request.CustomerId <= 0)
        {
            throw new ArgumentException(ServiceMessages.InvalidCustomerId);
        }

        if (request.ProductId <= 0)
        {
            throw new ArgumentException(ServiceMessages.InvalidProductId);
        }

        if (request.Quantity <= 0)
        {
            throw new ArgumentException(ServiceMessages.InvalidQuantity);
        }

        var customer = await _cartRepo.GetCustomerByIdAsync(request.CustomerId);

        if (customer is null)
        {
            throw new KeyNotFoundException(ServiceMessages.CustomerNotFound);
        }

        var product = await _productsRepo.GetProductByIdAsync(request.ProductId);

        if (product is null)
        {
            throw new KeyNotFoundException(ServiceMessages.ProductNotFound);
        }

        if (!product.IsActive)
        {
            throw new InvalidOperationException(ServiceMessages.ProductNotActive);
        }

        if (product.IsOutOfStock)
        {
            throw new InvalidOperationException(ServiceMessages.ProductOutOfStock);
        }

        if (product.IsLimitedQuantity && product.AvailableStock.HasValue && request.Quantity > product.AvailableStock.Value)
        {
            throw new InvalidOperationException(
                string.Format(ServiceMessages.QuantityExceedsStock, product.AvailableStock.Value));
        }

        var cart = await _cartRepo.GetCartByCustomerIdAsync(request.CustomerId);

        if (cart is null)
        {
            cart = await _cartRepo.CreateCartAsync(request.CustomerId);
        }

        var existingItem = await _cartRepo.GetCartItemAsync(cart.Id, request.ProductId);

        if (existingItem is not null)
        {
            await _cartRepo.UpdateCartItemAsync(existingItem, request.Quantity);
        }
        else
        {
            await _cartRepo.AddCartItemAsync(cart.Id, request.ProductId, request.Quantity, product.Price);
        }

        var updatedCart = await _cartRepo.GetCartWithItemsAsync(cart.Id);

        return BuildCartResponse(updatedCart!);
    }

    private static CartResponse BuildCartResponse(Order cart)
    {
        var response = new CartResponse
        {
            OrderId = cart.Id,
            CustomerId = cart.CustomerId,
            Status = cart.Status ?? string.Empty,
            Items = new List<CartItemResponse>()
        };

        foreach (var item in cart.OrderItems)
        {
            var quantity = item.Quantity ?? 0;
            var unitPrice = item.UnitPriceCents ?? 0;

            var cartItem = new CartItemResponse
            {
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? string.Empty,
                Quantity = quantity,
                UnitPriceCents = unitPrice,
                TotalPriceCents = quantity * unitPrice
            };

            response.Items.Add(cartItem);
        }

        response.TotalCents = response.Items.Sum(item => item.TotalPriceCents);

        return response;
    }
}
