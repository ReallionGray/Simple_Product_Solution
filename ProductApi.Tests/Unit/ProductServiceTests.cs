using FluentAssertions;
using ProductApi.Dtos;
using ProductApi.Repositories;
using ProductApi.Services;

namespace ProductApi.Tests.Unit;

public sealed class ProductServiceTests
{
    [Fact]
    public async Task CreateProductAsync_ShouldReturnProductResponse_WhenRequestIsValid()
    {
        var repository = new InMemoryProductRepository();
        var service = new ProductService(repository);

        var dto = new ProductCreateDto
        {
            Name = "Laptop",
            Description = "16GB RAM",
            Colour = "Black",
            Price = 1299.99m
        };

        var result = await service.CreateProductAsync(dto);

        result.Should().NotBeNull();
        result.Name.Should().Be("Laptop");
        result.Colour.Should().Be("Black");
        result.Price.Should().Be(1299.99m);
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task GetProductsAsync_ShouldReturnFilteredResults_WhenColourProvided()
    {
        var repository = new InMemoryProductRepository();
        var service = new ProductService(repository);

        await service.CreateProductAsync(new ProductCreateDto { Name = "Item 1", Colour = "Red", Price = 9.99m });
        await service.CreateProductAsync(new ProductCreateDto { Name = "Item 2", Colour = "Blue", Price = 19.99m });

        var results = await service.GetProductsAsync(new ProductQueryDto { Colour = "red" });

        results.Should().ContainSingle(product => product.Colour == "Red");
    }

    [Fact]
    public async Task GetProductsAsync_ShouldApplyMultipleFilters_WhenProvided()
    {
        var repository = new InMemoryProductRepository();
        var service = new ProductService(repository);

        await service.CreateProductAsync(new ProductCreateDto { Name = "Red Shirt", Colour = "Red", Price = 25m });
        await service.CreateProductAsync(new ProductCreateDto { Name = "Blue Shirt", Colour = "Blue", Price = 35m });
        await service.CreateProductAsync(new ProductCreateDto { Name = "Red Hat", Colour = "Red", Price = 15m });

        var results = await service.GetProductsAsync(new ProductQueryDto { Name = "shirt", Colour = "red", MinPrice = 20m });

        results.Should().ContainSingle(product => product.Name == "Red Shirt");
    }
}
