using cc.falaqfood.api.Models;

namespace cc.falaqfood.api.Services;

public class LoggingCallEventPublisher : ICallEventPublisher
{
    private readonly ILogger<LoggingCallEventPublisher> _logger;

    public LoggingCallEventPublisher(ILogger<LoggingCallEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(string eventType, Call call)
    {
        _logger.LogInformation("[Event] {EventType} published for call {CallId} (status={Status})",
            eventType, call.Id, call.Status);
        return Task.CompletedTask;
    }
}