using ECWebApi.Repositories.Models.Common;
using ECWebApi.Repositories.Models.Category;
using ECWebApi.Repositories.Models.Product;
using ECWebApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECWebApi.Controllers;

/// <summary>
/// Provides product and category listing endpoints.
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
    /// Gets categories with their products and images with pagination. If categoryId is provided, returns only that category; otherwise returns all categories.
    /// </summary>
    /// <param name="categoryId">Optional category ID to filter by specific category</param>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 10)</param>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<CategoryWithProductsResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCategories([FromQuery] long? categoryId = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            if (pageNumber < 1 || pageSize < 1)
            {
                var badRequestResponse = new ApiResponse<object>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Success = false,
                    Message = "Invalid pagination parameters.",
                    Data = null,
                    Errors = new ApiError
                    {
                        Code = "INVALID_PARAMETERS",
                        Details = new List<string> { "pageNumber and pageSize must be greater than 0." }
                    },
                    CorrelationId = HttpContext.TraceIdentifier
                };

                return BadRequest(badRequestResponse);
            }

            var (data, pagination) = await _productsService.GetCategoriesWithProductsAndImagesAsync(categoryId, pageNumber, pageSize);

            var response = new ApiResponse<List<CategoryWithProductsResponse>>
            {
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Categories with products retrieved successfully.",
                Data = data,
                Pagination = pagination,
                CorrelationId = HttpContext.TraceIdentifier
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            var errorResponse = new ApiResponse<List<CategoryWithProductsResponse>>
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Success = false,
                Message = "An error occurred while retrieving categories.",
                Data = null,
                Errors = new ApiError
                {
                    Code = "INTERNAL_ERROR",
                    Details = new List<string> { ex.Message }
                },
                CorrelationId = HttpContext.TraceIdentifier
            };

            return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
        }
    }

    /// <summary>
    /// Gets product details by id.
    /// </summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiResponse<ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductById(long id)
    {
        var product = await _productsService.GetProductDetailsAsync(id);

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
