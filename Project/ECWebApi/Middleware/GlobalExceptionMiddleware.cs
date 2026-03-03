using Microsoft.AspNetCore.Mvc;

namespace ECWebApi.Middleware;

/// <summary>
/// Handles unhandled exceptions globally.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ArgumentException exception)
        {
            _logger.LogWarning(exception, "Business validation exception occurred.");
            await WriteProblemDetailsAsync(context, StatusCodes.Status400BadRequest, "Validation failed", exception.Message);
        }
        catch (KeyNotFoundException exception)
        {
            _logger.LogWarning(exception, "Resource not found exception occurred.");
            await WriteProblemDetailsAsync(context, StatusCodes.Status404NotFound, "Resource not found", exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogWarning(exception, "Business rule violation exception occurred.");
            await WriteProblemDetailsAsync(context, StatusCodes.Status422UnprocessableEntity, "Business rule violation", exception.Message);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception occurred.");
            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Unexpected server error",
                "An error occurred. Please contact support.");
        }
    }

    private static async Task WriteProblemDetailsAsync(HttpContext context, int statusCode, string title, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{statusCode}",
            Title = title,
            Status = statusCode,
            Detail = detail,
            Instance = context.Request.Path
        };

        problemDetails.Extensions["correlationId"] = context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
