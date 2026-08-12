using cc.falaqfood.api.Models;
using cc.falaqfood.api.Services;
using Microsoft.AspNetCore.Mvc;

namespace cc.falaqfood.api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly ICallService _calls;

    public ReportsController(ICallService calls)
    {
        _calls = calls;
    }

    [HttpGet("summary")]
    public ActionResult<object> GetSummary()
    {
        var history = _calls.GetHistory().ToList();
        var active = _calls.GetActiveCalls().ToList();

        var handledCalls = history.Where(c => c.HandleTimeSeconds.HasValue).ToList();
        var avgHandleTime = handledCalls.Count > 0
            ? handledCalls.Average(c => c.HandleTimeSeconds!.Value)
            : 0;

        return Ok(new
        {
            activeCalls = active.Count,
            completedCalls = history.Count(c => c.Status == CallStatus.Ended),
            missedCalls = history.Count(c => c.Status == CallStatus.Missed),
            averageHandleTimeSeconds = Math.Round(avgHandleTime, 1),
            inboundVsOutbound = new
            {
                inbound = history.Count(c => c.Direction == CallDirection.Inbound),
                outbound = history.Count(c => c.Direction == CallDirection.Outbound)
            }
        });
    }
}