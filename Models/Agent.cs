namespace CallCenterPlatform.Api.Models;

public enum AgentStatus
{
    Offline,
    Available,
    Busy,
    OnBreak
}

public class Agent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public AgentStatus Status { get; set; } = AgentStatus.Offline;
    public DateTime LastStatusChangeUtc { get; set; } = DateTime.UtcNow;
}