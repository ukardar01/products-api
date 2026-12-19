namespace Products.Infrastructure.Auth;

public sealed class DemoAuthOptions
{
    public const string SectionName = "DemoAuth";

    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
