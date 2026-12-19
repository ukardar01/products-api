namespace Products.Application.Products;

public sealed record CreateProductRequest(
    string Name,
    string Colour,
    decimal Price,
    string? Description);
