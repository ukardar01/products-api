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
        _handler = new GetProductsHandler(_repository, validator, Options.Create(new PagingOptions()));
    }

    [Fact]
    public async Task Returns_all_products_when_no_filter_is_supplied()
    {
        var result = await _handler.HandleAsync(Query(), CancellationToken.None);

        result.Items.Should().HaveCount(4);
        result.TotalCount.Should().Be(4);
    }

    [Fact]
    public async Task Filters_by_colour_ignoring_case()
    {
        var result = await _handler.HandleAsync(Query(colour: "red"), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.Items.Should().OnlyContain(x => x.Colour == "Red");
    }

    [Fact]
    public async Task Searches_by_name()
    {
        var result = await _handler.HandleAsync(Query(search: "tee"), CancellationToken.None);

        result.Items.Should().ContainSingle(x => x.Name == "Classic Tee");
    }

    [Fact]
    public async Task Sorts_by_price_descending()
    {
        var result = await _handler.HandleAsync(Query(sortBy: "price", sortDir: "desc"), CancellationToken.None);

        result.Items.Select(x => x.Price).Should().BeInDescendingOrder();
    }

    [Fact]
    public async Task Returns_empty_list_for_unknown_colour()
    {
        var result = await _handler.HandleAsync(Query(colour: "Purple"), CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Returns_requested_page()
    {
        var result = await _handler.HandleAsync(Query(page: 2, pageSize: 2), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(4);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(2);
    }

    [Fact]
    public async Task Rejects_paging_when_only_page_is_supplied()
    {
        var act = () => _handler.HandleAsync(Query(page: 1), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    private static GetProductsQuery Query(
        string? colour = null,
        string? search = null,
        string? sortBy = null,
        string? sortDir = null,
        int? page = null,
        int? pageSize = null) =>
        new(colour, search, sortBy, sortDir, page, pageSize);
}
