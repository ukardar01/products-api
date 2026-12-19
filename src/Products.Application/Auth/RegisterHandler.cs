using FluentValidation;
using Products.Application.Abstractions;
using Products.Application.Common;
using Products.Domain.Entities;

namespace Products.Application.Auth;

public sealed class RegisterHandler
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IRefreshTokenStore _refreshTokens;
    private readonly IValidator<RegisterRequest> _validator;

    public RegisterHandler(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        IRefreshTokenStore refreshTokens,
        IValidator<RegisterRequest> validator)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _refreshTokens = refreshTokens;
        _validator = validator;
    }

    public async Task<LoginResponse> HandleAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var existing = await _users.GetByUsernameAsync(request.Username, cancellationToken);
        if (existing is not null)
        {
            throw new ConflictException("That username is already taken.");
        }

        var user = User.Create(request.Username, _passwordHasher.Hash(request.Password));
        await _users.AddAsync(user, cancellationToken);

        var (token, expiresAtUtc) = _tokenGenerator.GenerateToken(user.Username);
        var refreshToken = _tokenGenerator.GenerateRefreshToken();
        await _refreshTokens.StoreAsync(user.Username, refreshToken, DateTime.UtcNow.AddDays(7), cancellationToken);

        return new LoginResponse(token, refreshToken, expiresAtUtc);
    }
}
