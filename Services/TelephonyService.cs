namespace cc.falaqfood.api.Services;

public class TelephonyService : ITelephonyService
{
    private readonly ILogger<TelephonyService> _logger;

    public TelephonyService(ILogger<TelephonyService> logger)
    {
        _logger = logger;
    }

    public Task<string> PlaceOutboundCallAsync(string fromNumber, string toNumber)
    {
        var providerCallId = $"mock-{Guid.NewGuid():N}";
        _logger.LogInformation("[Telephony] Dialing {ToNumber} from {FromNumber} (providerCallId={ProviderCallId})",
            toNumber, fromNumber, providerCallId);
        return Task.FromResult(providerCallId);
    }

    public Task AnswerAsync(string providerCallId)
    {
        _logger.LogInformation("[Telephony] Answer {ProviderCallId}", providerCallId);
        return Task.CompletedTask;
    }

    public Task HoldAsync(string providerCallId)
    {
        _logger.LogInformation("[Telephony] Hold {ProviderCallId}", providerCallId);
        return Task.CompletedTask;
    }

    public Task TransferAsync(string providerCallId, string targetExtension)
    {
        _logger.LogInformation("[Telephony] Transfer {ProviderCallId} to {TargetExtension}", providerCallId, targetExtension);
        return Task.CompletedTask;
    }

    public Task HangUpAsync(string providerCallId)
    {
        _logger.LogInformation("[Telephony] Hang up {ProviderCallId}", providerCallId);
        return Task.CompletedTask;
    }
}