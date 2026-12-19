using FluentAssertions;
using FluentValidation;
using Products.Application.Common;
using Products.Application.Products;
using Products.Domain.Entities;

namespace Products.UnitTests;

public class UpdateAndDeleteProductHandlerTests
{
    private readonly FakeProductRepository _repository = new();
    private readonly UpdateProductHandler _updateHandler;
    private readonly DeleteProductHandler _deleteHandler;
    private readonly Product _existing;

    public UpdateAndDeleteProductHandlerTests()
    {
        _existing = Product.Create("Desk Lamp", "Black", 34.5m, "Adjustable arm");
        _repository.Products.Add(_existing);
        var events = new FakeEventPublisher();
        _updateHandler = new UpdateProductHandler(_repository, events, new UpdateProductValidator());
        _deleteHandler = new DeleteProductHandler(_repository, events);
    }

    [Fact]
    public async Task Updates_an_existing_product()
    {
        var result = await _updateHandler.HandleAsync(
            _existing.Id,
            new UpdateProductRequest("Desk Lamp", "White", 39.99m, "LED"),
            CancellationToken.None);

        result.Colour.Should().Be("White");
        result.Price.Should().Be(39.99m);
        result.Description.Should().Be("LED");
        _existing.Colour.Should().Be("White");
    }

    [Fact]
    public async Task Update_throws_when_product_does_not_exist()
    {
        var act = () => _updateHandler.HandleAsync(
            Guid.NewGuid(),
            new UpdateProductRequest("Mug", "Red", 10m, null),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Update_rejects_invalid_values()
    {
        var act = () => _updateHandler.HandleAsync(
            _existing.Id,
            new UpdateProductRequest("", "Red", 10m, null),
            CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
        _existing.Name.Should().Be("Desk Lamp");
    }

    [Fact]
    public async Task Deletes_an_existing_product()
    {
        await _deleteHandler.HandleAsync(_existing.Id, CancellationToken.None);

        _repository.Products.Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_throws_when_product_does_not_exist()
    {
        var act = () => _deleteHandler.HandleAsync(Guid.NewGuid(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _repository.Products.Should().ContainSingle();
    }
}
