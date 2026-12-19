using Microsoft.Extensions.Options;
using Products.Application.Abstractions;

namespace Products.Infrastructure.Auth;

public sealed class DemoUserAuthenticator : IUserAuthenticator
{
    private readonly DemoAuthOptions _options;
    private readonly IPasswordHasher _passwordHasher;

    public DemoUserAuthenticator(IOptions<DemoAuthOptions> options, IPasswordHasher passwordHasher)
    {
        _options = options.Value;
        _passwordHasher = passwordHasher;
    }

    public bool ValidateCredentials(string username, string password)
    {
        return string.Equals(username, _options.Username, StringComparison.OrdinalIgnoreCase)
            && _passwordHasher.Verify(password, _options.PasswordHash);
    }
}
