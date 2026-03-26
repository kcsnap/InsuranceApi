namespace InsuranceApi.Core.Models;

public class AuditLog
{
    public Guid AuditId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public DateTimeOffset Timestamp { get; set; }
    public string? Details { get; set; }
}
