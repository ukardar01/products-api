namespace Products.Application.Auth;

public sealed record LoginResponse(string Token, DateTime ExpiresAtUtc);
