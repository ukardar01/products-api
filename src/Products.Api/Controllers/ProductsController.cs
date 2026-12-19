using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Products.Application.Products;

namespace Products.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createProduct;
    private readonly GetProductsHandler _getProducts;
    private readonly GetProductByIdHandler _getProductById;
    private readonly UpdateProductHandler _updateProduct;
    private readonly DeleteProductHandler _deleteProduct;

    public ProductsController(
        CreateProductHandler createProduct,
        GetProductsHandler getProducts,
        GetProductByIdHandler getProductById,
        UpdateProductHandler updateProduct,
        DeleteProductHandler deleteProduct)
    {
        _createProduct = createProduct;
        _getProducts = getProducts;
        _getProductById = getProductById;
        _updateProduct = updateProduct;
        _deleteProduct = deleteProduct;
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _createProduct.HandleAsync(request, cancellationToken);
        return Created($"/api/products/{created.Id}", created);
    }

    [HttpGet]
    public async Task<ActionResult<PagedProducts>> Get(
        [FromQuery] string? colour,
        [FromQuery] string? search,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortDir,
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        CancellationToken cancellationToken)
    {
        var result = await _getProducts.HandleAsync(
            new GetProductsQuery(colour, search, sortBy, sortDir, page, pageSize),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await _getProductById.HandleAsync(id, cancellationToken);
        return Ok(product);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductDto>> Update(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _updateProduct.HandleAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _deleteProduct.HandleAsync(id, cancellationToken);
        return NoContent();
    }
}
