namespace Products.Application.Products;

public sealed record GetProductsQuery(string? Colour, int? Page, int? PageSize);
