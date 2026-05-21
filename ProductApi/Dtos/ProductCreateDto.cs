namespace ProductApi.Dtos;

public sealed class ProductCreateDto
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string Colour { get; init; }
    public decimal Price { get; init; }
}
