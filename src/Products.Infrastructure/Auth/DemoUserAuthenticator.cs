using Microsoft.Extensions.Options;
using Products.Application.Abstractions;

namespace Products.Infrastructure.Auth;

// Demo-only credential check. Replace with a real identity store before any shared deployment.
public sealed class DemoUserAuthenticator : IUserAuthenticator
{
    private readonly DemoAuthOptions _options;

    public DemoUserAuthenticator(IOptions<DemoAuthOptions> options)
    {
        _options = options.Value;
    }

    public bool ValidateCredentials(string username, string password)
    {
        return string.Equals(username, _options.Username, StringComparison.OrdinalIgnoreCase)
            && password == _options.Password;
    }
}
