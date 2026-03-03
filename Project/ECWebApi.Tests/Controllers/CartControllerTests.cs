using ECWebApi.Controllers;
using ECWebApi.Repositories.Models.Cart;
using ECWebApi.Repositories.Models.Common;
using ECWebApi.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ECWebApi.Tests.Controllers;

/// <summary>
/// Unit tests for cart controller.
/// </summary>
public class CartControllerTests
{
    [Fact]
    public async Task AddToCart_WhenRequestIsValid_ShouldReturn201WithCartResponse()
    {
        var cartServiceMock = new Mock<ICartService>();
        var expectedCart = new CartResponse
        {
            OrderId = 10,
            CustomerId = 1,
            Status = "cart",
            Items = new List<CartItemResponse>
            {
                new CartItemResponse
                {
                    ProductId = 1,
                    ProductName = "Test Product",
                    Quantity = 2,
                    UnitPriceCents = 1000,
                    TotalPriceCents = 2000
                }
            },
            TotalCents = 2000
        };

        cartServiceMock
            .Setup(service => service.AddToCartAsync(It.IsAny<AddToCartRequest>()))
            .ReturnsAsync(expectedCart);

        var controller = new CartController(cartServiceMock.Object);
        controller.ControllerContext = BuildControllerContext();

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 2 };

        var actionResult = await controller.AddToCart(request);

        var objectResult = actionResult as ObjectResult;
        objectResult.Should().NotBeNull();
        objectResult!.StatusCode.Should().Be(StatusCodes.Status201Created);

        var apiResponse = objectResult.Value as ApiResponse<CartResponse>;
        apiResponse.Should().NotBeNull();
        apiResponse!.Success.Should().BeTrue();
        apiResponse.Data.Should().NotBeNull();
        apiResponse.Data!.OrderId.Should().Be(10);
        apiResponse.Data.Items.Should().HaveCount(1);
        apiResponse.Data.TotalCents.Should().Be(2000);
    }

    [Fact]
    public async Task AddToCart_WhenServiceThrowsArgumentException_ShouldPropagateException()
    {
        var cartServiceMock = new Mock<ICartService>();
        cartServiceMock
            .Setup(service => service.AddToCartAsync(It.IsAny<AddToCartRequest>()))
            .ThrowsAsync(new ArgumentException("Customer id must be greater than zero."));

        var controller = new CartController(cartServiceMock.Object);
        controller.ControllerContext = BuildControllerContext();

        var request = new AddToCartRequest { CustomerId = 0, ProductId = 1, Quantity = 1 };

        var action = async () => await controller.AddToCart(request);

        await action.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Customer id must be greater than zero.");
    }

    [Fact]
    public async Task AddToCart_WhenServiceThrowsKeyNotFoundException_ShouldPropagateException()
    {
        var cartServiceMock = new Mock<ICartService>();
        cartServiceMock
            .Setup(service => service.AddToCartAsync(It.IsAny<AddToCartRequest>()))
            .ThrowsAsync(new KeyNotFoundException("No product found for the requested id."));

        var controller = new CartController(cartServiceMock.Object);
        controller.ControllerContext = BuildControllerContext();

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 99, Quantity = 1 };

        var action = async () => await controller.AddToCart(request);

        await action.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("No product found for the requested id.");
    }

    [Fact]
    public async Task AddToCart_WhenServiceThrowsInvalidOperationException_ShouldPropagateException()
    {
        var cartServiceMock = new Mock<ICartService>();
        cartServiceMock
            .Setup(service => service.AddToCartAsync(It.IsAny<AddToCartRequest>()))
            .ThrowsAsync(new InvalidOperationException("Requested quantity exceeds available stock of 3 units."));

        var controller = new CartController(cartServiceMock.Object);
        controller.ControllerContext = BuildControllerContext();

        var request = new AddToCartRequest { CustomerId = 1, ProductId = 1, Quantity = 5 };

        var action = async () => await controller.AddToCart(request);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Requested quantity exceeds available stock of 3 units.");
    }

    private static ControllerContext BuildControllerContext()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.TraceIdentifier = "test-correlation-id";

        return new ControllerContext
        {
            HttpContext = httpContext
        };
    }
}
