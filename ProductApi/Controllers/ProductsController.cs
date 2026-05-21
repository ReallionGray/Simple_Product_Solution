using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Dtos;
using ProductApi.Services;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] ProductQueryDto query, CancellationToken cancellationToken)
    {
        var products = await _productService.GetProductsAsync(query, cancellationToken);
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] ProductCreateDto createDto, CancellationToken cancellationToken)
    {
        var createdProduct = await _productService.CreateProductAsync(createDto, cancellationToken);
        return CreatedAtAction(nameof(GetProducts), new { id = createdProduct.Id }, createdProduct);
    }
}
