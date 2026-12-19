using FluentAssertions;
using FluentValidation;
using Products.Application.Products;

namespace Products.UnitTests;

public class CreateProductHandlerTests
{
    private readonly FakeProductRepository _repository = new();
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _handler = new CreateProductHandler(_repository, new FakeEventPublisher(), new CreateProductValidator());
    }

    [Fact]
    public async Task Creates_product_when_request_is_valid()
    {
        var result = await _handler.HandleAsync(
            new CreateProductRequest("Desk Lamp", "Black", 34.5m, "Adjustable arm"),
            CancellationToken.None);

        result.Name.Should().Be("Desk Lamp");
        result.Colour.Should().Be("Black");
        result.Price.Should().Be(34.5m);
        _repository.Products.Should().ContainSingle();
    }

    [Theory]
    [InlineData("", "Red", 10)]
    [InlineData("Mug", "", 10)]
    [InlineData("Mug", "Red", 0)]
    public async Task Rejects_invalid_product(string name, string colour, decimal price)
    {
        var act = () => _handler.HandleAsync(
            new CreateProductRequest(name, colour, price, null),
            CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        _repository.Products.Should().BeEmpty();
    }
}
