using cc.falaqfood.api.Data;
using cc.falaqfood.api.Models;

namespace cc.falaqfood.api.Services;

public interface ICallService
{
    Task<Call> StartInboundCallAsync(string fromNumber, string toNumber);
    Task<Call> StartOutboundCallAsync(string fromNumber, string toNumber, Guid agentId);
    Task<Call?> AnswerAsync(Guid callId, Guid agentId);
    Task<Call?> HoldAsync(Guid callId);
    Task<Call?> TransferAsync(Guid callId, string targetExtension);
    Task<Call?> EndAsync(Guid callId, string? notes);
    IEnumerable<Call> GetActiveCalls();
    IEnumerable<Call> GetHistory();
}

