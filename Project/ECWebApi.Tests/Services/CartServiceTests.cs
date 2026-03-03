using ECWebApi.Entities.Entities;
using ECWebApi.Repositories.Interfaces;
using ECWebApi.Repositories.Models.Cart;
using ECWebApi.Services.Services;
using ECWebApi.Services.Utility;
using FluentAssertions;
using Moq;

namespace ECWebApi.Tests.Services;

/// <summary>
/// Unit tests for cart service.
/// </summary>
public class CartServiceTests
{
    [Fact]
    public async Task AddToCartAsync_WhenCustomerIdIsInvalid_ShouldThrowArgumentException()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();
        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 0, ProductId = 1, Quantity = 1 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().ThrowAsync<ArgumentException>()
            .WithMessage(ServiceMessages.InvalidCustomerId);
    }

    [Fact]
    public async Task AddToCartAsync_WhenProductIdIsInvalid_ShouldThrowArgumentException()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();
        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 0, Quantity = 1 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().ThrowAsync<ArgumentException>()
            .WithMessage(ServiceMessages.InvalidProductId);
    }

    [Fact]
    public async Task AddToCartAsync_WhenQuantityIsInvalid_ShouldThrowArgumentException()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();
        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 0 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().ThrowAsync<ArgumentException>()
            .WithMessage(ServiceMessages.InvalidQuantity);
    }

    [Fact]
    public async Task AddToCartAsync_WhenCustomerNotFound_ShouldThrowKeyNotFoundException()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();
        cartRepoMock.Setup(repo => repo.GetCustomerByIdAsync(99)).ReturnsAsync((Customer?)null);
        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 99, ProductId = 1, Quantity = 1 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage(ServiceMessages.CustomerNotFound);
    }

    [Fact]
    public async Task AddToCartAsync_WhenProductNotFound_ShouldThrowKeyNotFoundException()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();
        cartRepoMock.Setup(repo => repo.GetCustomerByIdAsync(1)).ReturnsAsync(BuildCustomer(1));
        productsRepoMock.Setup(repo => repo.GetProductByIdAsync(99)).ReturnsAsync((Product?)null);
        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 99, Quantity = 1 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage(ServiceMessages.ProductNotFound);
    }

    [Fact]
    public async Task AddToCartAsync_WhenProductIsNotActive_ShouldThrowInvalidOperationException()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();
        cartRepoMock.Setup(repo => repo.GetCustomerByIdAsync(1)).ReturnsAsync(BuildCustomer(1));
        productsRepoMock.Setup(repo => repo.GetProductByIdAsync(1))
            .ReturnsAsync(BuildProduct(isActive: false, isOutOfStock: false));
        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 1 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage(ServiceMessages.ProductNotActive);
    }

    [Fact]
    public async Task AddToCartAsync_WhenProductIsOutOfStock_ShouldThrowInvalidOperationException()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();
        cartRepoMock.Setup(repo => repo.GetCustomerByIdAsync(1)).ReturnsAsync(BuildCustomer(1));
        productsRepoMock.Setup(repo => repo.GetProductByIdAsync(1))
            .ReturnsAsync(BuildProduct(isActive: true, isOutOfStock: true));
        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 1 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage(ServiceMessages.ProductOutOfStock);
    }

    [Fact]
    public async Task AddToCartAsync_WhenQuantityExceedsAvailableStock_ShouldThrowInvalidOperationException()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();
        cartRepoMock.Setup(repo => repo.GetCustomerByIdAsync(1)).ReturnsAsync(BuildCustomer(1));
        productsRepoMock.Setup(repo => repo.GetProductByIdAsync(1))
            .ReturnsAsync(BuildProduct(isActive: true, isOutOfStock: false, isLimitedQuantity: true, availableStock: 3));
        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 5 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage(string.Format(ServiceMessages.QuantityExceedsStock, 3));
    }

    [Fact]
    public async Task AddToCartAsync_WhenNoCartExists_ShouldCreateCartAndAddItem()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();

        cartRepoMock.Setup(repo => repo.GetCustomerByIdAsync(1)).ReturnsAsync(BuildCustomer(1));
        var product = BuildProduct(isActive: true, isOutOfStock: false);
        productsRepoMock.Setup(repo => repo.GetProductByIdAsync(1)).ReturnsAsync(product);

        cartRepoMock.Setup(repo => repo.GetCartByCustomerIdAsync(1)).ReturnsAsync((Order?)null);
        cartRepoMock.Setup(repo => repo.CreateCartAsync(1)).ReturnsAsync(new Order { Id = 10, CustomerId = 1, Status = "cart" });
        cartRepoMock.Setup(repo => repo.GetCartItemAsync(10, 1)).ReturnsAsync((OrderItem?)null);
        cartRepoMock.Setup(repo => repo.AddCartItemAsync(10, 1, 2, product.Price))
            .ReturnsAsync(new OrderItem { Id = 100, OrderId = 10, ProductId = 1, Quantity = 2, UnitPriceCents = product.Price });

        var cartWithItems = BuildCartWithItems(orderId: 10, customerId: 1, product: product, quantity: 2);
        cartRepoMock.Setup(repo => repo.GetCartWithItemsAsync(10)).ReturnsAsync(cartWithItems);

        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 2 };

        var result = await service.AddToCartAsync(request);

        result.Should().NotBeNull();
        result.OrderId.Should().Be(10);
        result.CustomerId.Should().Be(1);
        result.Items.Should().HaveCount(1);
        result.Items[0].Quantity.Should().Be(2);
        result.Items[0].ProductId.Should().Be(1);
    }

    [Fact]
    public async Task AddToCartAsync_WhenCartExistsAndItemExists_ShouldUpdateItemQuantity()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();

        cartRepoMock.Setup(repo => repo.GetCustomerByIdAsync(1)).ReturnsAsync(BuildCustomer(1));
        var product = BuildProduct(isActive: true, isOutOfStock: false);
        productsRepoMock.Setup(repo => repo.GetProductByIdAsync(1)).ReturnsAsync(product);

        var existingCart = new Order { Id = 10, CustomerId = 1, Status = "cart" };
        cartRepoMock.Setup(repo => repo.GetCartByCustomerIdAsync(1)).ReturnsAsync(existingCart);

        var existingItem = new OrderItem { Id = 100, OrderId = 10, ProductId = 1, Quantity = 1, UnitPriceCents = product.Price };
        cartRepoMock.Setup(repo => repo.GetCartItemAsync(10, 1)).ReturnsAsync(existingItem);
        cartRepoMock.Setup(repo => repo.UpdateCartItemAsync(existingItem, 3))
            .ReturnsAsync(new OrderItem { Id = 100, OrderId = 10, ProductId = 1, Quantity = 3, UnitPriceCents = product.Price });

        var cartWithItems = BuildCartWithItems(orderId: 10, customerId: 1, product: product, quantity: 3);
        cartRepoMock.Setup(repo => repo.GetCartWithItemsAsync(10)).ReturnsAsync(cartWithItems);

        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 3 };

        var result = await service.AddToCartAsync(request);

        result.Should().NotBeNull();
        result.Items[0].Quantity.Should().Be(3);
        cartRepoMock.Verify(repo => repo.UpdateCartItemAsync(existingItem, 3), Times.Once);
        cartRepoMock.Verify(repo => repo.AddCartItemAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task AddToCartAsync_WhenProductHasNoStockLimit_ShouldNotValidateQuantity()
    {
        var cartRepoMock = new Mock<ICartRepo>();
        var productsRepoMock = new Mock<IProductsRepo>();

        cartRepoMock.Setup(repo => repo.GetCustomerByIdAsync(1)).ReturnsAsync(BuildCustomer(1));
        var product = BuildProduct(isActive: true, isOutOfStock: false, isLimitedQuantity: false, availableStock: null);
        productsRepoMock.Setup(repo => repo.GetProductByIdAsync(1)).ReturnsAsync(product);

        cartRepoMock.Setup(repo => repo.GetCartByCustomerIdAsync(1)).ReturnsAsync((Order?)null);
        cartRepoMock.Setup(repo => repo.CreateCartAsync(1)).ReturnsAsync(new Order { Id = 10, CustomerId = 1, Status = "cart" });
        cartRepoMock.Setup(repo => repo.GetCartItemAsync(10, 1)).ReturnsAsync((OrderItem?)null);
        cartRepoMock.Setup(repo => repo.AddCartItemAsync(10, 1, 100, product.Price))
            .ReturnsAsync(new OrderItem { Id = 100, OrderId = 10, ProductId = 1, Quantity = 100, UnitPriceCents = product.Price });

        var cartWithItems = BuildCartWithItems(orderId: 10, customerId: 1, product: product, quantity: 100);
        cartRepoMock.Setup(repo => repo.GetCartWithItemsAsync(10)).ReturnsAsync(cartWithItems);

        var service = new CartService(cartRepoMock.Object, productsRepoMock.Object);

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 100 };

        var action = async () => await service.AddToCartAsync(request);

        await action.Should().NotThrowAsync();
    }

    private static Customer BuildCustomer(long id)
    {
        return new Customer
        {
            Id = id,
            Email = $"customer{id}@example.com",
            Name = $"Customer {id}",
            Status = "active",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    private static Product BuildProduct(
        bool isActive,
        bool isOutOfStock,
        bool isLimitedQuantity = false,
        int? availableStock = null)
    {
        return new Product
        {
            Id = 1,
            Name = "Test Product",
            Slug = "test-product",
            Price = 1000,
            Status = "active",
            IsActive = isActive,
            IsOutOfStock = isOutOfStock,
            IsLimitedQuantity = isLimitedQuantity,
            AvailableStock = availableStock,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    private static Order BuildCartWithItems(long orderId, long customerId, Product product, int quantity)
    {
        var orderItem = new OrderItem
        {
            Id = 100,
            OrderId = orderId,
            ProductId = product.Id,
            Quantity = quantity,
            UnitPriceCents = product.Price,
            Product = product,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return new Order
        {
            Id = orderId,
            CustomerId = customerId,
            Status = "cart",
            TotalCents = quantity * product.Price,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            OrderItems = new List<OrderItem> { orderItem }
        };
    }
}
