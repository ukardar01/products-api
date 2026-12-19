namespace Products.Application.Abstractions;

public interface IUserAuthenticator
{
    bool ValidateCredentials(string username, string password);
}
