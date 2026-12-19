using Products.Domain.Entities;

namespace Products.Application.Products;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Colour,
    decimal Price,
    string? Description,
    DateTime CreatedAtUtc)
{
    public static ProductDto FromEntity(Product product) =>
        new(product.Id, product.Name, product.Colour, product.Price, product.Description, product.CreatedAtUtc);
}
