using cc.falaqfood.api.Models;

namespace cc.falaqfood.api.Services;

public interface IAgentService
{
    IEnumerable<Agent> GetAll();
    Agent? GetById(Guid id);
    Agent Create(Agent agent);
    Task<Agent?> SetStatusAsync(Guid id, AgentStatus status);
}

