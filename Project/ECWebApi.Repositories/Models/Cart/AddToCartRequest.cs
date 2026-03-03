namespace ECWebApi.Repositories.Models.Cart;

/// <summary>
/// Request model for adding an item to the cart.
/// </summary>
public class AddToCartRequest
{
    public long CustomerId { get; set; }

    public long ProductId { get; set; }

    public int Quantity { get; set; }
}
