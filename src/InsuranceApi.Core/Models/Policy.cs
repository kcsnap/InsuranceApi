using InsuranceApi.Core.Enums;

namespace InsuranceApi.Core.Models;

public class Policy
{
    public Guid PolicyId { get; set; }
    public string PolicyNumber { get; set; } = string.Empty;
    public PolicyType PolicyType { get; set; }
    public Guid HolderId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal PremiumAmount { get; set; }
    public PolicyStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
