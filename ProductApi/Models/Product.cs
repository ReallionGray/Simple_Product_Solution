namespace ProductApi.Models;

public sealed class Product
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Colour { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}
