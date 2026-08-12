using cc.falaqfood.api.Models;
using cc.falaqfood.api.Services;
using Microsoft.AspNetCore.Mvc;

namespace cc.falaqfood.api.Controllers;

[ApiController]
[Route("api/agents")]
public class AgentsController : ControllerBase
{
    private readonly IAgentService _agents;

    public AgentsController(IAgentService agents)
    {
        _agents = agents;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Agent>> GetAll() => Ok(_agents.GetAll());

    [HttpGet("{id:guid}")]
    public ActionResult<Agent> GetById(Guid id)
    {
        var agent = _agents.GetById(id);
        return agent is null ? NotFound() : Ok(agent);
    }

    [HttpPost]
    public ActionResult<Agent> Create([FromBody] CreateAgentRequest request)
    {
        var agent = new Agent
        {
            Name = request.Name,
            Email = request.Email,
            Extension = request.Extension
        };
        var created = _agents.Create(agent);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<ActionResult<Agent>> SetStatus(Guid id, [FromBody] SetAgentStatusRequest request)
    {
        var agent = await _agents.SetStatusAsync(id, request.Status);
        return agent is null ? NotFound() : Ok(agent);
    }
}

public record CreateAgentRequest(string Name, string Email, string Extension);
public record SetAgentStatusRequest(AgentStatus Status);