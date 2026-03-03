namespace ECWebApi.Repositories.Models.Cart;

/// <summary>
/// Response model for the customer's cart.
/// </summary>
public class CartResponse
{
    public long OrderId { get; set; }

    public long CustomerId { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<CartItemResponse> Items { get; set; } = new();

    public int TotalCents { get; set; }
}
