namespace Products.Application.Abstractions;

public interface IRefreshTokenStore
{
    Task StoreAsync(string username, string refreshToken, DateTime expiresAtUtc, CancellationToken cancellationToken);
    Task<string?> RedeemAsync(string refreshToken, CancellationToken cancellationToken);
}
