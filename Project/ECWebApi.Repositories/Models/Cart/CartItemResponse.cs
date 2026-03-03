namespace ECWebApi.Repositories.Models.Cart;

/// <summary>
/// Response model for a single cart item.
/// </summary>
public class CartItemResponse
{
    public long ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int UnitPriceCents { get; set; }

    public int TotalPriceCents { get; set; }
}
