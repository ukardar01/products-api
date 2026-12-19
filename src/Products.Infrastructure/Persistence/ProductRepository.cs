using Microsoft.EntityFrameworkCore;
using Products.Application.Abstractions;
using Products.Application.Products;
using Products.Domain.Entities;

namespace Products.Infrastructure.Persistence;

public sealed class ProductRepository : IProductRepository
{
    private readonly ProductsDbContext _db;

    public ProductRepository(ProductsDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken)
    {
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Product product, CancellationToken cancellationToken)
    {
        _db.Products.Remove(product);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetAsync(
        ProductSearch search,
        CancellationToken cancellationToken)
    {
        var query = _db.Products.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search.Colour))
        {
            var colour = search.Colour.Trim().ToLower();
            query = query.Where(x => x.Colour.ToLower() == colour);
        }

        if (!string.IsNullOrWhiteSpace(search.Search))
        {
            var term = search.Search.Trim().ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        query = ApplySort(query, search.SortBy, search.SortDir);

        if (search.Skip.HasValue)
        {
            query = query.Skip(search.Skip.Value);
        }

        if (search.Take.HasValue)
        {
            query = query.Take(search.Take.Value);
        }

        var items = await query.ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    private static IQueryable<Product> ApplySort(IQueryable<Product> query, string sortBy, string sortDir)
    {
        var descending = sortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);

        return sortBy.ToLowerInvariant() switch
        {
            "colour" => descending ? query.OrderByDescending(x => x.Colour) : query.OrderBy(x => x.Colour),
            // SQLite cannot ORDER BY decimal, so the sort uses a floating-point conversion.
            "price" => descending ? query.OrderByDescending(x => (double)x.Price) : query.OrderBy(x => (double)x.Price),
            "createdatutc" => descending ? query.OrderByDescending(x => x.CreatedAtUtc) : query.OrderBy(x => x.CreatedAtUtc),
            _ => descending ? query.OrderByDescending(x => x.Name) : query.OrderBy(x => x.Name)
        };
    }
}
