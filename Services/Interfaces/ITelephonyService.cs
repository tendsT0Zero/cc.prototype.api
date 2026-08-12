namespace cc.falaqfood.api.Services;

public interface ITelephonyService
{
    Task<string> PlaceOutboundCallAsync(string fromNumber, string toNumber);
    Task AnswerAsync(string providerCallId);
    Task HoldAsync(string providerCallId);
    Task TransferAsync(string providerCallId, string targetExtension);
    Task HangUpAsync(string providerCallId);
}
