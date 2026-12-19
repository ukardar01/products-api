using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.Options;
using Products.Application.Common;
using Products.Application.Products;
using Products.Domain.Entities;

namespace Products.UnitTests;

public class GetProductsHandlerTests
{
    private readonly FakeProductRepository _repository = new();
    private readonly GetProductsHandler _handler;

    public GetProductsHandlerTests()
    {
        _repository.Products.AddRange(
        [
            Product.Create("Classic Tee", "Red", 19.99m, null),
            Product.Create("Wool Beanie", "Red", 14.00m, null),
            Product.Create("Running Shorts", "Blue", 29.50m, null),
            Product.Create("Canvas Tote", "Green", 12.75m, null)
        ]);

        var validator = new GetProductsValidator(Options.Create(new PagingOptions()));
        _handler = new GetProductsHandler(_repository, validator);
    }

    [Fact]
    public async Task Returns_all_products_when_no_filter_is_supplied()
    {
        var result = await _handler.HandleAsync(new GetProductsQuery(null, null, null), CancellationToken.None);

        result.Items.Should().HaveCount(4);
        result.TotalCount.Should().Be(4);
    }

    [Fact]
    public async Task Filters_by_colour_ignoring_case()
    {
        var result = await _handler.HandleAsync(new GetProductsQuery("red", null, null), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.Items.Should().OnlyContain(x => x.Colour == "Red");
    }

    [Fact]
    public async Task Returns_empty_list_for_unknown_colour()
    {
        var result = await _handler.HandleAsync(new GetProductsQuery("Purple", null, null), CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Returns_requested_page()
    {
        var result = await _handler.HandleAsync(new GetProductsQuery(null, 2, 2), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(4);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(2);
    }

    [Fact]
    public async Task Rejects_paging_when_only_page_is_supplied()
    {
        var act = () => _handler.HandleAsync(new GetProductsQuery(null, 1, null), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }
}
