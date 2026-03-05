using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace ECWebApi.Utility;

/// <summary>
/// Minimal authentication scheme handler that bridges the ASP.NET Core authorization
/// system with the custom BearerAuthenticationMiddleware.
/// The actual token validation and user context setup is performed by BearerAuthenticationMiddleware.
/// This handler simply confirms the already-authenticated user to satisfy the [Authorize] attribute.
/// </summary>
public class BearerSchemeHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public BearerSchemeHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var isAuthenticated = Context.User?.Identity?.IsAuthenticated;

        if (isAuthenticated != true || Context.User is null)
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var ticket = new AuthenticationTicket(Context.User, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
