using FluentValidation;
using Products.Application.Abstractions;
using Products.Domain.Entities;

namespace Products.Application.Products;

public sealed class CreateProductHandler
{
    private readonly IProductRepository _products;
    private readonly IValidator<CreateProductRequest> _validator;

    public CreateProductHandler(IProductRepository products, IValidator<CreateProductRequest> validator)
    {
        _products = products;
        _validator = validator;
    }

    public async Task<ProductDto> HandleAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = Product.Create(request.Name, request.Colour, request.Price, request.Description);
        await _products.AddAsync(product, cancellationToken);

        return ProductDto.FromEntity(product);
    }
}
