using Products.Application.Abstractions;

namespace Products.UnitTests;

internal sealed class FakeJwtTokenGenerator : IJwtTokenGenerator
{
    public (string Token, DateTime ExpiresAtUtc) GenerateToken(string username) =>
        ("access", DateTime.UtcNow.AddHours(1));

    public string GenerateRefreshToken() => "refresh";
}
