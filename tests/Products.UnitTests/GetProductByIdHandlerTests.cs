using FluentAssertions;
using Products.Application.Common;
using Products.Application.Products;
using Products.Domain.Entities;

namespace Products.UnitTests;

public class GetProductByIdHandlerTests
{
    [Fact]
    public async Task Returns_product_when_it_exists()
    {
        var repository = new FakeProductRepository();
        var product = Product.Create("Desk Lamp", "Black", 34.5m, null);
        repository.Products.Add(product);

        var result = await new GetProductByIdHandler(repository).HandleAsync(product.Id, CancellationToken.None);

        result.Id.Should().Be(product.Id);
        result.Name.Should().Be("Desk Lamp");
    }

    [Fact]
    public async Task Throws_when_product_does_not_exist()
    {
        var act = () => new GetProductByIdHandler(new FakeProductRepository())
            .HandleAsync(Guid.NewGuid(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
