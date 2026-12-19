using Products.Application.Abstractions;

namespace Products.UnitTests;

internal sealed class FakeEventPublisher : IEventPublisher
{
    public List<string> Events { get; } = [];

    public Task PublishAsync(string eventName, object payload, CancellationToken cancellationToken)
    {
        Events.Add(eventName);
        return Task.CompletedTask;
    }
}
