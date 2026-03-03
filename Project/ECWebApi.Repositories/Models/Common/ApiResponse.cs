namespace ECWebApi.Repositories.Models.Common;

/// <summary>
/// Standardized API response contract.
/// </summary>
/// <typeparam name="T">Response data payload type.</typeparam>
public class ApiResponse<T>
{
    public int StatusCode { get; set; }

    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public T? Data { get; set; }

    public ApiError? Errors { get; set; }

    public string CorrelationId { get; set; } = string.Empty;

    /// <summary>
    /// Pagination metadata for paginated responses.
    /// </summary>
    public PaginationMetadata? Pagination { get; set; }
}
