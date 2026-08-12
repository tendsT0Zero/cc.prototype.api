using System.Collections.Concurrent;
using cc.falaqfood.api.Models;

namespace cc.falaqfood.api.Data;


public class InMemoryStore
{
    public ConcurrentDictionary<Guid, Agent> Agents { get; } = new();
    public ConcurrentDictionary<Guid, Call> Calls { get; } = new();
    public ConcurrentDictionary<Guid, CrmContact> CrmContacts { get; } = new();

    public InMemoryStore()
    {
        Seed();
    }

    private void Seed()
    {
        var agents = new[]
        {
            new Agent { Name = "Rafiq Islam", Email = "rafiq@company.com", Extension = "101", Status = AgentStatus.Available },
            new Agent { Name = "Nusrat Jahan", Email = "nusrat@company.com", Extension = "102", Status = AgentStatus.Offline },
        };
        foreach (var a in agents) Agents[a.Id] = a;

        var contacts = new[]
        {
            new CrmContact { Name = "Karim Chowdhury", Phone = "+8801710000001", Company = "Chowdhury Traders", LastInteractionSummary = "Asked about invoice #4521, unresolved." },
            new CrmContact { Name = "Farhana Akter", Phone = "+8801710000002", Company = "Akter Textiles", LastInteractionSummary = "Renewed annual contract last month." },
        };
        foreach (var c in contacts) CrmContacts[c.Id] = c;
    }
}