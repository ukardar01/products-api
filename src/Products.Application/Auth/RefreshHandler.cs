using Products.Application.Abstractions;

namespace Products.Application.Auth;

public sealed class RefreshHandler
{
    private readonly IRefreshTokenStore _refreshTokens;
    private readonly IJwtTokenGenerator _tokenGenerator;

    public RefreshHandler(IRefreshTokenStore refreshTokens, IJwtTokenGenerator tokenGenerator)
    {
        _refreshTokens = refreshTokens;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<LoginResponse?> HandleAsync(RefreshRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return null;
        }

        var username = await _refreshTokens.RedeemAsync(request.RefreshToken, cancellationToken);
        if (username is null)
        {
            return null;
        }

        var (token, expiresAtUtc) = _tokenGenerator.GenerateToken(username);
        var refreshToken = _tokenGenerator.GenerateRefreshToken();
        await _refreshTokens.StoreAsync(username, refreshToken, DateTime.UtcNow.AddDays(7), cancellationToken);

        return new LoginResponse(token, refreshToken, expiresAtUtc);
    }
}
