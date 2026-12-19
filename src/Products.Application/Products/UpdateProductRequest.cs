namespace Products.Application.Products;

public sealed record UpdateProductRequest(
    string Name,
    string Colour,
    decimal Price,
    string? Description);
