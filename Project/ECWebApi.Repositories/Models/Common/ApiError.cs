namespace ECWebApi.Repositories.Models.Common;

/// <summary>
/// Error details for API responses.
/// </summary>
public class ApiError
{
    public string Code { get; set; } = string.Empty;

    public List<string> Details { get; set; } = new();
}
