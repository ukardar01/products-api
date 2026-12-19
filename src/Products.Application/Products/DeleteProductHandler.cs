using Products.Application.Abstractions;
using Products.Application.Common;

namespace Products.Application.Products;

public sealed class DeleteProductHandler
{
    private readonly IProductRepository _products;
    private readonly IEventPublisher _events;

    public DeleteProductHandler(IProductRepository products, IEventPublisher events)
    {
        _products = products;
        _events = events;
    }

    public async Task HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product '{id}' was not found.");

        await _products.DeleteAsync(product, cancellationToken);
        await _events.PublishAsync("ProductDeleted", new { product.Id, product.Name }, cancellationToken);
    }
}
