using ECWebApi.Repositories.Models.Common;
using ECWebApi.Repositories.Models.Product;
using ECWebApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECWebApi.Controllers;

/// <summary>
/// Provides product endpoints.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductsService _productsService;

    public ProductsController(IProductsService productsService)
    {
        _productsService = productsService;
    }

    /// <summary>
    /// Gets all products.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ProductResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _productsService.GetProductsAsync();
        var response = new ApiResponse<List<ProductResponse>>
        {
            StatusCode = StatusCodes.Status200OK,
            Success = true,
            Message = "Products retrieved successfully.",
            Data = products,
            CorrelationId = HttpContext.TraceIdentifier
        };

        return Ok(response);
    }

    /// <summary>
    /// Gets product details by id.
    /// </summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductById(long id)
    {
        var product = await _productsService.GetProductByIdAsync(id);

        if (product is null)
        {
            var notFoundResponse = new ApiResponse<object>
            {
                StatusCode = StatusCodes.Status404NotFound,
                Success = false,
                Message = "Product not found.",
                Data = null,
                Errors = new ApiError
                {
                    Code = "NOT_FOUND",
                    Details = new List<string> { "No product found for the requested id." }
                },
                CorrelationId = HttpContext.TraceIdentifier
            };

            return NotFound(notFoundResponse);
        }

        var response = new ApiResponse<ProductResponse>
        {
            StatusCode = StatusCodes.Status200OK,
            Success = true,
            Message = "Product retrieved successfully.",
            Data = product,
            CorrelationId = HttpContext.TraceIdentifier
        };

        return Ok(response);
    }
}
