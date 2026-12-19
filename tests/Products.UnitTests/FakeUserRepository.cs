using Products.Application.Abstractions;
using Products.Domain.Entities;

namespace Products.UnitTests;

internal sealed class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = [];

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        var normalized = username.Trim().ToLowerInvariant();
        return Task.FromResult(Users.FirstOrDefault(x => x.NormalizedUsername == normalized));
    }

    public Task AddAsync(User user, CancellationToken cancellationToken)
    {
        Users.Add(user);
        return Task.CompletedTask;
    }
}
