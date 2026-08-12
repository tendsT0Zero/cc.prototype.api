using cc.falaqfood.api.Data;
using cc.falaqfood.api.Models;

namespace cc.falaqfood.api.Services;

public class CallService : ICallService
{
    private readonly InMemoryStore _store;
    private readonly ITelephonyService _telephony;
    private readonly ICrmService _crm;
    private readonly ICallEventPublisher _events;

    private readonly Dictionary<Guid, string> _providerCallIds = new();

    public CallService(
        InMemoryStore store,
        ITelephonyService telephony,
        ICrmService crm,
        ICallEventPublisher events)
    {
        _store = store;
        _telephony = telephony;
        _crm = crm;
        _events = events;
    }

    public async Task<Call> StartInboundCallAsync(string fromNumber, string toNumber)
    {
        var call = new Call
        {
            Direction = CallDirection.Inbound,
            FromNumber = fromNumber,
            ToNumber = toNumber,
            Status = CallStatus.Ringing
        };

        var contact = await _crm.LookupByPhoneAsync(fromNumber);
        if (contact is not null)
            call.CrmContactId = contact.Id;

        _store.Calls[call.Id] = call;
        await _events.PublishAsync("call.ringing", call);
        return call;
    }

    public async Task<Call> StartOutboundCallAsync(string fromNumber, string toNumber, Guid agentId)
    {
        var call = new Call
        {
            Direction = CallDirection.Outbound,
            FromNumber = fromNumber,
            ToNumber = toNumber,
            AgentId = agentId,
            Status = CallStatus.Ringing
        };

        var contact = await _crm.LookupByPhoneAsync(toNumber);
        if (contact is not null)
            call.CrmContactId = contact.Id;

        var providerCallId = await _telephony.PlaceOutboundCallAsync(fromNumber, toNumber);
        _providerCallIds[call.Id] = providerCallId;

        _store.Calls[call.Id] = call;
        await _events.PublishAsync("call.dialing", call);
        return call;
    }

    public async Task<Call?> AnswerAsync(Guid callId, Guid agentId)
    {
        if (!_store.Calls.TryGetValue(callId, out var call))
            return null;

        call.Status = CallStatus.Answered;
        call.AgentId = agentId;
        call.AnsweredAtUtc = DateTime.UtcNow;

        if (_providerCallIds.TryGetValue(callId, out var providerCallId))
            await _telephony.AnswerAsync(providerCallId);

        await _events.PublishAsync("call.answered", call);
        return call;
    }

    public async Task<Call?> HoldAsync(Guid callId)
    {
        if (!_store.Calls.TryGetValue(callId, out var call))
            return null;

        call.Status = CallStatus.OnHold;

        if (_providerCallIds.TryGetValue(callId, out var providerCallId))
            await _telephony.HoldAsync(providerCallId);

        await _events.PublishAsync("call.hold", call);
        return call;
    }

    public async Task<Call?> TransferAsync(Guid callId, string targetExtension)
    {
        if (!_store.Calls.TryGetValue(callId, out var call))
            return null;

        call.Status = CallStatus.Transferred;

        if (_providerCallIds.TryGetValue(callId, out var providerCallId))
            await _telephony.TransferAsync(providerCallId, targetExtension);

        await _events.PublishAsync("call.transferred", call);
        return call;
    }

    public async Task<Call?> EndAsync(Guid callId, string? notes)
    {
        if (!_store.Calls.TryGetValue(callId, out var call))
            return null;

        call.Status = CallStatus.Ended;
        call.EndedAtUtc = DateTime.UtcNow;
        call.Notes = notes;

        if (_providerCallIds.TryGetValue(callId, out var providerCallId))
            await _telephony.HangUpAsync(providerCallId);

        await _events.PublishAsync("call.ended", call);
        return call;
    }

    public IEnumerable<Call> GetActiveCalls() =>
        _store.Calls.Values
            .Where(c => c.Status is CallStatus.Ringing or CallStatus.Answered or CallStatus.OnHold)
            .OrderByDescending(c => c.StartedAtUtc);

    public IEnumerable<Call> GetHistory() =>
        _store.Calls.Values
            .Where(c => c.Status is CallStatus.Ended or CallStatus.Missed)
            .OrderByDescending(c => c.StartedAtUtc);
}