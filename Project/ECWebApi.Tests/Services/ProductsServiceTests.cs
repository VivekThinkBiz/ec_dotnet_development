using AutoMapper;
using ECWebApi.Entities.Entities;
using ECWebApi.Repositories.Interfaces;
using ECWebApi.Services.Mapping;
using ECWebApi.Services.Services;
using FluentAssertions;
using Moq;

namespace ECWebApi.Tests.Services;

/// <summary>
/// Unit tests for products service.
/// </summary>
public class ProductsServiceTests
{
    [Fact]
    public async Task GetProductsAsync_ShouldReturnMappedProducts()
    {
        var mapper = BuildMapper();
        var repoMock = new Mock<IProductsRepo>();
        repoMock
            .Setup(item => item.GetProductsAsync())
            .ReturnsAsync(new List<Product>
            {
                new() { Id = 1, Name = "Product 1", Description = "Desc", Price = 1050, Slug = "product-1", Status = "active", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            });

        var service = new ProductsService(repoMock.Object, mapper);

        var result = await service.GetProductsAsync();

        result.Should().HaveCount(1);
        result[0].Name.Should().Be("Product 1");
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenIdInvalid_ShouldThrowArgumentException()
    {
        var mapper = BuildMapper();
        var repoMock = new Mock<IProductsRepo>();
        var service = new ProductsService(repoMock.Object, mapper);

        var action = async () => await service.GetProductByIdAsync(0);

        await action.Should().ThrowAsync<ArgumentException>();
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenProductMissing_ShouldReturnNull()
    {
        var mapper = BuildMapper();
        var repoMock = new Mock<IProductsRepo>();
        repoMock.Setup(item => item.GetProductByIdAsync(5)).ReturnsAsync((Product?)null);
        var service = new ProductsService(repoMock.Object, mapper);

        var result = await service.GetProductByIdAsync(5);

        result.Should().BeNull();
    }

    private static IMapper BuildMapper()
    {
        var mapperConfig = new MapperConfiguration(config =>
        {
            config.AddProfile<ProductMappingProfile>();
        });

        return mapperConfig.CreateMapper();
    }
}
