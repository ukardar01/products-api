using FluentValidation;
using Microsoft.Extensions.Options;
using Products.Application.Abstractions;
using Products.Application.Common;

namespace Products.Application.Products;

public sealed class GetProductsHandler
{
    private readonly IProductRepository _products;
    private readonly IValidator<GetProductsQuery> _validator;
    private readonly PagingOptions _paging;

    public GetProductsHandler(
        IProductRepository products,
        IValidator<GetProductsQuery> validator,
        IOptions<PagingOptions> paging)
    {
        _products = products;
        _validator = validator;
        _paging = paging.Value;
    }

    public async Task<PagedProducts> HandleAsync(GetProductsQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var page = query.Page ?? 1;
        var pageSize = query.PageSize ?? _paging.DefaultPageSize;
        var paged = query.Page.HasValue && query.PageSize.HasValue;

        // Filter in the query so a colour or name lookup does not pull the full table into memory.
        var (items, totalCount) = await _products.GetAsync(
            new ProductSearch(
                query.Colour,
                query.Search,
                string.IsNullOrWhiteSpace(query.SortBy) ? "name" : query.SortBy,
                string.IsNullOrWhiteSpace(query.SortDir) ? "asc" : query.SortDir,
                paged ? (page - 1) * pageSize : null,
                paged ? pageSize : null),
            cancellationToken);

        return new PagedProducts(
            items.Select(ProductDto.FromEntity).ToList(),
            paged ? page : 1,
            paged ? pageSize : totalCount,
            totalCount);
    }
}
