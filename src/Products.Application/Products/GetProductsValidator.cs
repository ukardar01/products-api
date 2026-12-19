using FluentValidation;
using Microsoft.Extensions.Options;
using Products.Application.Common;

namespace Products.Application.Products;

public sealed class GetProductsValidator : AbstractValidator<GetProductsQuery>
{
    private static readonly string[] SortFields = ["name", "colour", "price", "createdAtUtc"];

    public GetProductsValidator(IOptions<PagingOptions> pagingOptions)
    {
        var maxPageSize = pagingOptions.Value.MaxPageSize;

        RuleFor(x => x.Colour).MaximumLength(50);
        RuleFor(x => x.Search).MaximumLength(100);

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .When(x => x.Page.HasValue);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, maxPageSize)
            .When(x => x.PageSize.HasValue);

        RuleFor(x => x)
            .Must(x => x.Page.HasValue == x.PageSize.HasValue)
            .WithMessage("Page and pageSize must be supplied together.");

        RuleFor(x => x.SortBy)
            .Must(value => string.IsNullOrWhiteSpace(value) || SortFields.Contains(value, StringComparer.OrdinalIgnoreCase))
            .WithMessage("SortBy must be name, colour, price, or createdAtUtc.");

        RuleFor(x => x.SortDir)
            .Must(value => string.IsNullOrWhiteSpace(value) || value.Equals("asc", StringComparison.OrdinalIgnoreCase) || value.Equals("desc", StringComparison.OrdinalIgnoreCase))
            .WithMessage("SortDir must be asc or desc.");
    }
}
