namespace Products.Application.Abstractions;

public interface IUserAuthenticator
{
    Task<bool> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken);
}
