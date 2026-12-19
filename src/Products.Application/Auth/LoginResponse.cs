namespace Products.Application.Auth;

public sealed record LoginResponse(
    string Token,
    string RefreshToken,
    DateTime ExpiresAtUtc);
