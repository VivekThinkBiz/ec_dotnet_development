namespace ECWebApi.Security;

/// <summary>
/// Static bearer token authentication settings.
/// </summary>
public class StaticBearerTokenOptions
{
    public const string SectionName = "StaticBearerToken";

    public string Token { get; set; } = string.Empty;
}
