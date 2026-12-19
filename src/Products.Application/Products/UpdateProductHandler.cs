using FluentValidation;
using Products.Application.Abstractions;
using Products.Application.Common;

namespace Products.Application.Products;

public sealed class UpdateProductHandler
{
    private readonly IProductRepository _products;
    private readonly IEventPublisher _events;
    private readonly IValidator<UpdateProductRequest> _validator;

    public UpdateProductHandler(
        IProductRepository products,
        IEventPublisher events,
        IValidator<UpdateProductRequest> validator)
    {
        _products = products;
        _events = events;
        _validator = validator;
    }

    public async Task<ProductDto> HandleAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await _products.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Product '{id}' was not found.");

        product.Update(request.Name, request.Colour, request.Price, request.Description);
        await _products.UpdateAsync(product, cancellationToken);

        var dto = ProductDto.FromEntity(product);
        await _events.PublishAsync("ProductUpdated", dto, cancellationToken);
        return dto;
    }
}
