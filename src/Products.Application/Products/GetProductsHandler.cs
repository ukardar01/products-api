using FluentValidation;
using Products.Application.Abstractions;

namespace Products.Application.Products;

public sealed class GetProductsHandler
{
    private readonly IProductRepository _products;
    private readonly IValidator<GetProductsQuery> _validator;

    public GetProductsHandler(IProductRepository products, IValidator<GetProductsQuery> validator)
    {
        _products = products;
        _validator = validator;
    }

    public async Task<PagedProducts> HandleAsync(GetProductsQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        int? skip = null;
        int? take = null;

        if (query.Page.HasValue && query.PageSize.HasValue)
        {
            skip = (query.Page.Value - 1) * query.PageSize.Value;
            take = query.PageSize.Value;
        }

        // Filter in the query so a colour lookup does not pull the full table into memory.
        var (items, totalCount) = await _products.GetAsync(query.Colour, skip, take, cancellationToken);

        return new PagedProducts(
            items.Select(ProductDto.FromEntity).ToList(),
            totalCount,
            query.Page,
            query.PageSize);
    }
}
