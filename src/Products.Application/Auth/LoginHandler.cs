using FluentValidation;
using Products.Application.Abstractions;

namespace Products.Application.Auth;

public sealed class LoginHandler
{
    private readonly IUserAuthenticator _authenticator;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IRefreshTokenStore _refreshTokens;
    private readonly IValidator<LoginRequest> _validator;

    public LoginHandler(
        IUserAuthenticator authenticator,
        IJwtTokenGenerator tokenGenerator,
        IRefreshTokenStore refreshTokens,
        IValidator<LoginRequest> validator)
    {
        _authenticator = authenticator;
        _tokenGenerator = tokenGenerator;
        _refreshTokens = refreshTokens;
        _validator = validator;
    }

    public async Task<LoginResponse?> HandleAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        if (!await _authenticator.ValidateCredentialsAsync(request.Username, request.Password, cancellationToken))
        {
            return null;
        }

        var (token, expiresAtUtc) = _tokenGenerator.GenerateToken(request.Username);
        var refreshToken = _tokenGenerator.GenerateRefreshToken();
        await _refreshTokens.StoreAsync(request.Username, refreshToken, DateTime.UtcNow.AddDays(7), cancellationToken);

        return new LoginResponse(token, refreshToken, expiresAtUtc);
    }
}
