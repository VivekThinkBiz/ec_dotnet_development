using ECWebApi.Repositories.Models.Common;
using ECWebApi.Repositories.Models.Category;
using ECWebApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECWebApi.Controllers;

/// <summary>
/// Provides category listing endpoints.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/categories")]
public class CategoriesController : ControllerBase
{
    private readonly IProductsService _productsService;

    public CategoriesController(IProductsService productsService)
    {
        _productsService = productsService;
    }

    /// <summary>
    /// Gets a minimal list of active categories.
    /// </summary>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<CategoryListResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCategoryList()
    {
        try
        {
            var data = await _productsService.GetCategoryListAsync();

            var response = new ApiResponse<List<CategoryListResponse>>
            {
                StatusCode = StatusCodes.Status200OK,
                Success = true,
                Message = "Categories retrieved successfully.",
                Data = data,
                CorrelationId = HttpContext.TraceIdentifier
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            var errorResponse = new ApiResponse<List<CategoryListResponse>>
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
}

