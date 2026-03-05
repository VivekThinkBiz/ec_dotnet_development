using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ECWebApi.Middleware;

/// <summary>
/// Combined middleware for request logging and global exception handling.
/// Logs incoming request details, response status, and execution time for every request.
/// Catches unhandled exceptions and returns a standardized RFC 7807 Problem Details response.
/// Prevents application crashes by handling all unhandled exceptions gracefully.
/// </summary>
public class RequestPipelineMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestPipelineMiddleware> _logger;

    public RequestPipelineMiddleware(RequestDelegate next, ILogger<RequestPipelineMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);

            stopwatch.Stop();

            LogRequestSummary(context, stopwatch.ElapsedMilliseconds);
        }
        catch (ArgumentException exception)
        {
            stopwatch.Stop();

            _logger.LogWarning(
                exception,
                "Business validation exception. Path: {Path} | Duration: {ElapsedMs}ms | CorrelationId: {CorrelationId}",
                context.Request.Path,
                stopwatch.ElapsedMilliseconds,
                context.TraceIdentifier);

            await WriteProblemDetailsAsync(context, StatusCodes.Status400BadRequest, "Validation failed", exception.Message);
        }
        catch (Exception exception)
        {
            stopwatch.Stop();

            _logger.LogError(
                exception,
                "Unhandled exception occurred. Path: {Path} | Duration: {ElapsedMs}ms | CorrelationId: {CorrelationId}",
                context.Request.Path,
                stopwatch.ElapsedMilliseconds,
                context.TraceIdentifier);

            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Unexpected server error",
                "An error occurred. Please contact support.");
        }
    }

    private void LogRequestSummary(HttpContext context, long elapsedMs)
    {
        var userId = context.User?.Identity?.IsAuthenticated == true
            ? context.User.Identity?.Name ?? "authenticated-user"
            : "anonymous";

        _logger.LogInformation(
            "HTTP {Method} {Path}{Query} responded {StatusCode} in {ElapsedMs}ms | CorrelationId: {CorrelationId} | User: {UserId}",
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString,
            context.Response.StatusCode,
            elapsedMs,
            context.TraceIdentifier,
            userId);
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
