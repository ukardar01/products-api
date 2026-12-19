using FluentValidation;
using Products.Application.Abstractions;
using Products.Domain.Entities;

namespace Products.Application.Products;

public sealed class CreateProductHandler
{
    private readonly IProductRepository _products;
    private readonly IEventPublisher _events;
    private readonly IValidator<CreateProductRequest> _validator;

    public CreateProductHandler(
        IProductRepository products,
        IEventPublisher events,
        IValidator<CreateProductRequest> validator)
    {
        _products = products;
        _events = events;
        _validator = validator;
    }

    public async Task<ProductDto> HandleAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = Product.Create(request.Name, request.Colour, request.Price, request.Description);
        await _products.AddAsync(product, cancellationToken);

        var dto = ProductDto.FromEntity(product);
        await _events.PublishAsync("ProductCreated", dto, cancellationToken);
        return dto;
    }
}
