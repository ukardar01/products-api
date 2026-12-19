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

    public ProductsController(CreateProductHandler createProduct, GetProductsHandler getProducts)
    {
        _createProduct = createProduct;
        _getProducts = getProducts;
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
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> Get(
        [FromQuery] string? colour,
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        CancellationToken cancellationToken)
    {
        var result = await _getProducts.HandleAsync(new GetProductsQuery(colour, page, pageSize), cancellationToken);

        // Unpaged calls still return a plain JSON array, which matches the original list contract.
        if (result.Page.HasValue && result.PageSize.HasValue)
        {
            Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
            Response.Headers["X-Page"] = result.Page.Value.ToString();
            Response.Headers["X-Page-Size"] = result.PageSize.Value.ToString();
        }

        return Ok(result.Items);
    }
}
