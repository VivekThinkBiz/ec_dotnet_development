namespace ECWebApi.Repositories.Models.Product;

/// <summary>
/// Product response model.
/// </summary>
public class ProductResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? LongDescription { get; set; }

    public int Price { get; set; }

    public decimal? PriceWithoutTax { get; set; }

    public decimal? PriceWithTax { get; set; }

    public decimal? TaxPercentage { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? ProductCode { get; set; }

    public string? MakerName { get; set; }

    public string? Size { get; set; }

    public bool IsActive { get; set; }

    public bool IsOutOfStock { get; set; }

    public bool IsLimitedQuantity { get; set; }

    public int? AvailableStock { get; set; }

    public DateOnly? AcceptanceDeadlineDate { get; set; }

    public bool DeliveryDateRequired { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// List of product images.
    /// </summary>
    public List<ProductImageResponse> Images { get; set; } = new();
}
