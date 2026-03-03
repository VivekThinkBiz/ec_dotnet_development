namespace ECWebApi.Repositories.Models.Product;

/// <summary>
/// Product image response model.
/// </summary>
public class ProductImageResponse
{
    /// <summary>
    /// Product image ID.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Associated product ID.
    /// </summary>
    public long ProductId { get; set; }

    /// <summary>
    /// Image URL.
    /// </summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Image type.
    /// </summary>
    public string ImageType { get; set; } = string.Empty;

    /// <summary>
    /// Sort order for displaying images.
    /// </summary>
    public int? SortOrder { get; set; }

    /// <summary>
    /// Content type of the image.
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    /// Original filename of the image.
    /// </summary>
    public string? OriginalFilename { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
