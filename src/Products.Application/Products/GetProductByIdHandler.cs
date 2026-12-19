using Products.Application.Abstractions;
using Products.Application.Common;

namespace Products.Application.Products;

public sealed class GetProductByIdHandler
{
    private readonly IProductRepository _products;

    public GetProductByIdHandler(IProductRepository products)
    {
        _products = products;
    }

    public async Task<ProductDto> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product '{id}' was not found.");

        return ProductDto.FromEntity(product);
    }
}
