namespace CallCenterPlatform.Api.Models;


public class CrmContact
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string? LastInteractionSummary { get; set; }
}