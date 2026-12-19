namespace Products.Application.Products;

public sealed record PagedProducts(
    IReadOnlyList<ProductDto> Items,
    int TotalCount,
    int? Page,
    int? PageSize);
