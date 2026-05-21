using ProductApi.Models;

namespace ProductApi.Repositories;

public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            return _products.Select(product => Clone(product)).ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IEnumerable<Product>> GetByColourAsync(string colour, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            return _products
                .Where(product => string.Equals(product.Colour, colour, StringComparison.OrdinalIgnoreCase))
                .Select(product => Clone(product))
                .ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            _products.Add(Clone(product));
        }
        finally
        {
            _lock.Release();
        }
    }

    private static Product Clone(Product product)
    {
        return new Product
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
