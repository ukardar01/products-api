using Products.Application.Abstractions;
using Products.Domain.Entities;

namespace Products.UnitTests;

internal sealed class FakeProductRepository : IProductRepository
{
    public List<Product> Products { get; } = [];

    public Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        Products.Add(product);
        return Task.CompletedTask;
    }

    public Task<(IReadOnlyList<Product> Items, int TotalCount)> GetAsync(
        string? colour,
        int? skip,
        int? take,
        CancellationToken cancellationToken)
    {
        IEnumerable<Product> query = Products;

        if (!string.IsNullOrWhiteSpace(colour))
        {
            query = query.Where(x => x.Colour.Equals(colour.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        var filtered = query.OrderBy(x => x.Name).ToList();
        var totalCount = filtered.Count;

        if (skip.HasValue)
        {
            filtered = filtered.Skip(skip.Value).ToList();
        }

        if (take.HasValue)
        {
            filtered = filtered.Take(take.Value).ToList();
        }

        return Task.FromResult(((IReadOnlyList<Product>)filtered, totalCount));
    }
}
