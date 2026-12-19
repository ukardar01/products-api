using FluentValidation;
using Products.Application.Abstractions;

namespace Products.Application.Auth;

public sealed class LoginHandler
{
    private readonly IUserAuthenticator _authenticator;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IValidator<LoginRequest> _validator;

    public LoginHandler(
        IUserAuthenticator authenticator,
        IJwtTokenGenerator tokenGenerator,
        IValidator<LoginRequest> validator)
    {
        _authenticator = authenticator;
        _tokenGenerator = tokenGenerator;
        _validator = validator;
    }

    public async Task<LoginResponse?> HandleAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        if (!_authenticator.ValidateCredentials(request.Username, request.Password))
        {
            return null;
        }

        var (token, expiresAtUtc) = _tokenGenerator.GenerateToken(request.Username);
        return new LoginResponse(token, expiresAtUtc);
    }
}
