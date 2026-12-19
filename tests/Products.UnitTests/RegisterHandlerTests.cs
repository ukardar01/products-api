using FluentAssertions;
using FluentValidation;
using Products.Application.Auth;
using Products.Application.Common;
using Products.Domain.Entities;

namespace Products.UnitTests;

public class RegisterHandlerTests
{
    [Fact]
    public async Task Registers_a_new_user()
    {
        var users = new FakeUserRepository();
        var handler = CreateHandler(users);

        var result = await handler.HandleAsync(new RegisterRequest("sam", "Password123!"), CancellationToken.None);

        result.Token.Should().Be("access");
        users.Users.Should().ContainSingle(x => x.Username == "sam");
    }

    [Fact]
    public async Task Rejects_a_duplicate_username()
    {
        var users = new FakeUserRepository();
        users.Users.Add(User.Create("sam", "hash"));
        var handler = CreateHandler(users);

        var act = () => handler.HandleAsync(new RegisterRequest("Sam", "Password123!"), CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Rejects_a_short_password()
    {
        var handler = CreateHandler(new FakeUserRepository());

        var act = () => handler.HandleAsync(new RegisterRequest("sam", "short"), CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    private static RegisterHandler CreateHandler(FakeUserRepository users)
    {
        return new RegisterHandler(
            users,
            new FakePasswordHasher(),
            new FakeJwtTokenGenerator(),
            new FakeRefreshTokenStore(),
            new RegisterValidator());
    }
}
