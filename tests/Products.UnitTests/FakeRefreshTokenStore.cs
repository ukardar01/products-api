using Products.Application.Abstractions;

namespace Products.UnitTests;

internal sealed class FakeRefreshTokenStore : IRefreshTokenStore
{
    public Task StoreAsync(string username, string refreshToken, DateTime expiresAtUtc, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    public Task<string?> RedeemAsync(string refreshToken, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(null);
}
