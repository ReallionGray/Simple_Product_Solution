using ProductApi.Dtos;
using ProductApi.Models;
using ProductApi.Repositories;

namespace ProductApi.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductResponseDto> CreateProductAsync(ProductCreateDto createDto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(createDto.Name))
            throw new ArgumentException("Product name is required.", nameof(createDto.Name));

        if (string.IsNullOrWhiteSpace(createDto.Colour))
            throw new ArgumentException("Product colour is required.", nameof(createDto.Colour));

        if (createDto.Price < 0)
            throw new ArgumentOutOfRangeException(nameof(createDto.Price), "Price cannot be negative.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = createDto.Name.Trim(),
            Description = createDto.Description?.Trim(),
            Colour = createDto.Colour.Trim(),
            Price = createDto.Price,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(product, cancellationToken);

        return MapToResponse(product);
    }

    public async Task<IEnumerable<ProductResponseDto>> GetProductsAsync(ProductQueryDto? query = null, CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetAllAsync(cancellationToken);

        if (query is not null)
        {
            var name = query.Name?.Trim();
            var description = query.Description?.Trim();
            var colour = query.Colour?.Trim();

            if (query.Id is not null && query.Id != Guid.Empty)
                products = products.Where(product => product.Id == query.Id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                products = products.Where(product => product.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(description))
                products = products.Where(product => (product.Description ?? string.Empty).Contains(description, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(colour))
                products = products.Where(product => string.Equals(product.Colour, colour, StringComparison.OrdinalIgnoreCase));

            if (query.MinPrice is not null)
                products = products.Where(product => product.Price >= query.MinPrice.Value);

            if (query.MaxPrice is not null)
                products = products.Where(product => product.Price <= query.MaxPrice.Value);

            if (query.CreatedAfter is not null)
                products = products.Where(product => product.CreatedAt >= query.CreatedAfter.Value);

            if (query.CreatedBefore is not null)
                products = products.Where(product => product.CreatedAt <= query.CreatedBefore.Value);
        }

        return products.Select(MapToResponse);
    }

    private static ProductResponseDto MapToResponse(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Colour = product.Colour,
            Price = product.Price,
            CreatedAt = product.CreatedAt
        };
    }
}
