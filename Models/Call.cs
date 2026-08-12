namespace CallCenterPlatform.Api.Models;

public enum CallDirection { Inbound, Outbound }

public enum CallStatus { Ringing, Answered, OnHold, Transferred, Ended, Missed }

public class Call
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public CallDirection Direction { get; set; }
    public CallStatus Status { get; set; } = CallStatus.Ringing;

    public string FromNumber { get; set; } = string.Empty;
    public string ToNumber { get; set; } = string.Empty;

    public Guid? AgentId { get; set; }
    public Guid? CrmContactId { get; set; }

    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? AnsweredAtUtc { get; set; }
    public DateTime? EndedAtUtc { get; set; }

    public string? Notes { get; set; }

    public int? HandleTimeSeconds =>
        AnsweredAtUtc.HasValue && EndedAtUtc.HasValue
            ? (int)(EndedAtUtc.Value - AnsweredAtUtc.Value).TotalSeconds
            : null;
}