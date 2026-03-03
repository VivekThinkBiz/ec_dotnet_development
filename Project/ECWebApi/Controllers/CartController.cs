using ECWebApi.Repositories.Models.Cart;
using ECWebApi.Repositories.Models.Common;
using ECWebApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECWebApi.Controllers;

/// <summary>
/// Provides cart endpoints.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/cart")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    /// <summary>
    /// Adds an item to the customer's cart.
    /// Validates quantity against available stock before adding.
    /// </summary>
    [HttpPost("items")]
    [ProducesResponseType(typeof(ApiResponse<CartResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        var cart = await _cartService.AddToCartAsync(request);

        var response = new ApiResponse<CartResponse>
        {
            StatusCode = StatusCodes.Status201Created,
            Success = true,
            Message = "Item added to cart successfully.",
            Data = cart,
            CorrelationId = HttpContext.TraceIdentifier
        };

        return StatusCode(StatusCodes.Status201Created, response);
    }
}
