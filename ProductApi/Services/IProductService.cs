using ProductApi.Dtos;

namespace ProductApi.Services;

public interface IProductService
{
    Task<ProductResponseDto> CreateProductAsync(ProductCreateDto createDto, CancellationToken cancellationToken = default);
    Task<IEnumerable<ProductResponseDto>> GetProductsAsync(ProductQueryDto? query = null, CancellationToken cancellationToken = default);
}
