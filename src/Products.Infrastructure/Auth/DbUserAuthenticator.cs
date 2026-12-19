using Products.Application.Abstractions;

namespace Products.Infrastructure.Auth;

public sealed class DbUserAuthenticator : IUserAuthenticator
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;

    public DbUserAuthenticator(IUserRepository users, IPasswordHasher passwordHasher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
    }

    public async Task<bool> ValidateCredentialsAsync(
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByUsernameAsync(username, cancellationToken);
        return user is not null && _passwordHasher.Verify(password, user.PasswordHash);
    }
}
