namespace Products.Application.Products;

public sealed record PagedProducts(
    IReadOnlyList<ProductDto> Items,
    int Page,
    int PageSize,
    int TotalCount);
