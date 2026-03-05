using System.Security.Claims;
using ECWebApi.Utility;
using Microsoft.AspNetCore.Authorization;

namespace ECWebApi.Middleware;

/// <summary>
/// Custom middleware that handles Bearer token authentication.
/// Reads the Authorization header, validates the static Bearer token,
/// extracts user claims from the JWT payload, and sets the user context.
/// Returns 401 Unauthorized if the token is missing or invalid.
/// Allows endpoints marked with [AllowAnonymous] to pass through without a token.
/// </summary>
public class BearerAuthenticationMiddleware
{
    private const string BearerPrefix = "Bearer ";

    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<BearerAuthenticationMiddleware> _logger;

    public BearerAuthenticationMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<BearerAuthenticationMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var isAnonymousAllowed = IsAnonymousEndpoint(context);

        if (isAnonymousAllowed)
        {
            await _next(context);
            return;
        }

        var authorizationHeader = context.Request.Headers.Authorization.ToString();

        if (string.IsNullOrWhiteSpace(authorizationHeader) ||
            !authorizationHeader.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "Request rejected: Authorization header is missing or does not start with 'Bearer'. Path: {Path} | CorrelationId: {CorrelationId}",
                context.Request.Path,
                context.TraceIdentifier);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                status = StatusCodes.Status401Unauthorized,
                message = "Unauthorized: A valid Bearer token is required."
            });
            return;
        }

        var incomingToken = authorizationHeader[BearerPrefix.Length..].Trim();
        var expectedToken = _configuration["StaticBearerToken:Token"] ?? string.Empty;

        if (!string.Equals(incomingToken, expectedToken, StringComparison.Ordinal))
        {
            _logger.LogWarning(
                "Request rejected: Invalid Bearer token provided. Path: {Path} | CorrelationId: {CorrelationId}",
                context.Request.Path,
                context.TraceIdentifier);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                status = StatusCodes.Status401Unauthorized,
                message = "Unauthorized: The provided Bearer token is invalid."
            });
            return;
        }

        var claims = JwtTokenHelper.ExtractClaims(incomingToken);
        var identity = new ClaimsIdentity(claims, "Bearer");
        context.User = new ClaimsPrincipal(identity);

        await _next(context);
    }

    private static bool IsAnonymousEndpoint(HttpContext context)
    {
        var endpoint = context.GetEndpoint();

        if (endpoint == null)
        {
            return false;
        }

        return endpoint.Metadata.GetMetadata<IAllowAnonymous>() != null;
    }
}
