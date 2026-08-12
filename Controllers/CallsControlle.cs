using cc.falaqfood.api.Models;
using cc.falaqfood.api.Services;
using Microsoft.AspNetCore.Mvc;

namespace cc.falaqfood.api.Controllers;

[ApiController]
[Route("api/calls")]
public class CallsController : ControllerBase
{
    private readonly ICallService _calls;

    public CallsController(ICallService calls)
    {
        _calls = calls;
    }

    // Simulates the webhook a real provider (Twilio etc.) would call
    // when an inbound call hits your number.
    [HttpPost("inbound")]
    public async Task<ActionResult<Call>> StartInbound([FromBody] StartInboundCallRequest request)
    {
        var call = await _calls.StartInboundCallAsync(request.FromNumber, request.ToNumber);
        return Ok(call);
    }

    [HttpPost("outbound")]
    public async Task<ActionResult<Call>> StartOutbound([FromBody] StartOutboundCallRequest request)
    {
        var call = await _calls.StartOutboundCallAsync(request.FromNumber, request.ToNumber, request.AgentId);
        return Ok(call);
    }

    [HttpPost("{id:guid}/answer")]
    public async Task<ActionResult<Call>> Answer(Guid id, [FromBody] AnswerCallRequest request)
    {
        var call = await _calls.AnswerAsync(id, request.AgentId);
        return call is null ? NotFound() : Ok(call);
    }

    [HttpPost("{id:guid}/hold")]
    public async Task<ActionResult<Call>> Hold(Guid id)
    {
        var call = await _calls.HoldAsync(id);
        return call is null ? NotFound() : Ok(call);
    }

    [HttpPost("{id:guid}/transfer")]
    public async Task<ActionResult<Call>> Transfer(Guid id, [FromBody] TransferCallRequest request)
    {
        var call = await _calls.TransferAsync(id, request.TargetExtension);
        return call is null ? NotFound() : Ok(call);
    }

    [HttpPost("{id:guid}/end")]
    public async Task<ActionResult<Call>> End(Guid id, [FromBody] EndCallRequest? request)
    {
        var call = await _calls.EndAsync(id, request?.Notes);
        return call is null ? NotFound() : Ok(call);
    }

    [HttpGet("active")]
    public ActionResult<IEnumerable<Call>> GetActive() => Ok(_calls.GetActiveCalls());

    [HttpGet("history")]
    public ActionResult<IEnumerable<Call>> GetHistory() => Ok(_calls.GetHistory());
}

public record StartInboundCallRequest(string FromNumber, string ToNumber);
public record StartOutboundCallRequest(string FromNumber, string ToNumber, Guid AgentId);
public record AnswerCallRequest(Guid AgentId);
public record TransferCallRequest(string TargetExtension);
public record EndCallRequest(string? Notes);