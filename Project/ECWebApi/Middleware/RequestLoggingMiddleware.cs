using System.Diagnostics;

namespace ECWebApi.Middleware;

/// <summary>
/// Logs request and response summary details.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

        var userId = context.User?.Identity?.IsAuthenticated == true
            ? context.User.Identity?.Name ?? "authenticated-user"
            : "anonymous";

        _logger.LogInformation(
            "HTTP {Method} {Path}{Query} responded {StatusCode} in {ElapsedMs}ms | CorrelationId: {CorrelationId} | User: {UserId}",
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds,
            context.TraceIdentifier,
            userId);
    }
}
