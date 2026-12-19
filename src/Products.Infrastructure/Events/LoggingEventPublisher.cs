using Microsoft.Extensions.Logging;
using Products.Application.Abstractions;

namespace Products.Infrastructure.Events;

public sealed class LoggingEventPublisher : IEventPublisher
{
    private readonly ILogger<LoggingEventPublisher> _logger;

    public LoggingEventPublisher(ILogger<LoggingEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(string eventName, object payload, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Published {EventName}: {@Payload}", eventName, payload);
        return Task.CompletedTask;
    }
}
