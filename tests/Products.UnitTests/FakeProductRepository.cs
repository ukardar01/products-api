using Products.Application.Abstractions;
using Products.Application.Products;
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

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(Products.FirstOrDefault(x => x.Id == id));
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Product product, CancellationToken cancellationToken)
    {
        Products.Remove(product);
        return Task.CompletedTask;
    }

    public Task<(IReadOnlyList<Product> Items, int TotalCount)> GetAsync(
        ProductSearch search,
        CancellationToken cancellationToken)
    {
        IEnumerable<Product> query = Products;

        if (!string.IsNullOrWhiteSpace(search.Colour))
        {
            query = query.Where(x => x.Colour.Equals(search.Colour.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search.Search))
        {
            query = query.Where(x => x.Name.Contains(search.Search.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        query = search.SortBy.ToLowerInvariant() switch
        {
            "price" => search.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase)
                ? query.OrderByDescending(x => x.Price)
                : query.OrderBy(x => x.Price),
            _ => search.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase)
                ? query.OrderByDescending(x => x.Name)
                : query.OrderBy(x => x.Name)
        };

        var filtered = query.ToList();
        var totalCount = filtered.Count;

        if (search.Skip.HasValue)
        {
            filtered = filtered.Skip(search.Skip.Value).ToList();
        }

        if (search.Take.HasValue)
        {
            filtered = filtered.Take(search.Take.Value).ToList();
        }

        return Task.FromResult(((IReadOnlyList<Product>)filtered, totalCount));
    }
}
