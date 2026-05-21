using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using ProductApi;
using ProductApi.Controllers;
using ProductApi.Dtos;

namespace ProductApi.Tests.Integration;

public sealed class ProductsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HealthEndpoint_ShouldAllowAnonymousAccess()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateAndQueryProducts_ShouldRequireAuthentication_ThenReturnProducts()
    {
        var client = _factory.CreateClient();

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new AuthRequest
        {
            Username = "admin",
            Password = "P@ssw0rd"
        });

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var auth = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        auth.Should().NotBeNull();
        auth!.Token.Should().NotBeNullOrWhiteSpace();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var createResponse = await client.PostAsJsonAsync("/api/products", new ProductCreateDto
        {
            Name = "Coffee Mug",
            Description = "White ceramic mug",
            Colour = "White",
            Price = 14.95m
        });

        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var productList = await client.GetFromJsonAsync<IEnumerable<ProductResponseDto>>("/api/products?colour=white");
        productList.Should().ContainSingle(product => product.Name == "Coffee Mug");
    }

    [Fact]
    public async Task ProductsEndpoint_ShouldReturnUnauthorized_WhenNoTokenProvided()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
