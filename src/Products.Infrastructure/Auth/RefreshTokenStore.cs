using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Products.Application.Abstractions;
using Products.Domain.Entities;
using Products.Infrastructure.Persistence;

namespace Products.Infrastructure.Auth;

public sealed class RefreshTokenStore : IRefreshTokenStore
{
    private readonly ProductsDbContext _db;

    public RefreshTokenStore(ProductsDbContext db)
    {
        _db = db;
    }

    public async Task StoreAsync(string username, string refreshToken, DateTime expiresAtUtc, CancellationToken cancellationToken)
    {
        _db.RefreshTokens.Add(RefreshToken.Create(username, Hash(refreshToken), expiresAtUtc));
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<string?> RedeemAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var hash = Hash(refreshToken);
        var stored = await _db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);
        if (stored is null || !stored.IsActive)
        {
            return null;
        }

        stored.Revoke();
        await _db.SaveChangesAsync(cancellationToken);
        return stored.Username;
    }

    private static string Hash(string value)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    }
}
