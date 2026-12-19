namespace Products.Application.Products;

public sealed record ProductSearch(
    string? Colour,
    string? Search,
    string SortBy,
    string SortDir,
    int? Skip,
    int? Take);
