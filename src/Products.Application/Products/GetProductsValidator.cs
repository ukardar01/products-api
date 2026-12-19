using FluentValidation;
using Microsoft.Extensions.Options;
using Products.Application.Common;

namespace Products.Application.Products;

public sealed class GetProductsValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsValidator(IOptions<PagingOptions> pagingOptions)
    {
        var maxPageSize = pagingOptions.Value.MaxPageSize;

        RuleFor(x => x.Colour).MaximumLength(50);

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .When(x => x.Page.HasValue);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, maxPageSize)
            .When(x => x.PageSize.HasValue);

        RuleFor(x => x)
            .Must(x => x.Page.HasValue == x.PageSize.HasValue)
            .WithMessage("Page and pageSize must be supplied together.");
    }
}
