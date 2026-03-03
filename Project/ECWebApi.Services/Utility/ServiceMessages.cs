namespace ECWebApi.Services.Utility;

/// <summary>
/// Shared service layer messages.
/// </summary>
public static class ServiceMessages
{
    public const string InvalidProductId = "Product id must be greater than zero.";

    public const string InvalidCustomerId = "Customer id must be greater than zero.";

    public const string CustomerNotFound = "No customer found for the requested id.";

    public const string InvalidQuantity = "Quantity must be greater than zero.";

    public const string ProductNotFound = "No product found for the requested id.";

    public const string ProductNotActive = "This product is currently unavailable.";

    public const string ProductOutOfStock = "This product is out of stock.";

    public const string QuantityExceedsStock = "Requested quantity exceeds available stock of {0} units.";
}
