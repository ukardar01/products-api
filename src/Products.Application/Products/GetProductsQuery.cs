namespace Products.Application.Products;

public sealed record GetProductsQuery(
    string? Colour,
    string? Search,
    string? SortBy,
    string? SortDir,
    int? Page,
    int? PageSize);
