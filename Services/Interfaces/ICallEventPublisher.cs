using cc.falaqfood.api.Models;

namespace cc.falaqfood.api.Services;

public interface ICallEventPublisher
{
    Task PublishAsync(string eventType, Call call);
}
