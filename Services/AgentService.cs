using cc.falaqfood.api.Data;
using cc.falaqfood.api.Hubs;
using cc.falaqfood.api.Models;
using Microsoft.AspNetCore.SignalR;

namespace cc.falaqfood.api.Services;

public class AgentService : IAgentService
{
    private readonly InMemoryStore _store;
    private readonly IHubContext<PresenceHub> _presenceHub;

    public AgentService(InMemoryStore store, IHubContext<PresenceHub> presenceHub)
    {
        _store = store;
        _presenceHub = presenceHub;
    }

    public IEnumerable<Agent> GetAll() => _store.Agents.Values.OrderBy(a => a.Name);

    public Agent? GetById(Guid id) => _store.Agents.GetValueOrDefault(id);

    public Agent Create(Agent agent)
    {
        _store.Agents[agent.Id] = agent;
        return agent;
    }

    public async Task<Agent?> SetStatusAsync(Guid id, AgentStatus status)
    {
        if (!_store.Agents.TryGetValue(id, out var agent))
            return null;

        agent.Status = status;
        agent.LastStatusChangeUtc = DateTime.UtcNow;

        await _presenceHub.Clients.All.SendAsync("agentStatusChanged", new
        {
            agentId = agent.Id,
            agent.Name,
            status = agent.Status.ToString()
        });

        return agent;
    }
}