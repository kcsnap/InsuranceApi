using InsuranceApi.Core.Enums;

namespace InsuranceApi.Core.Models;

public class Claim
{
    public Guid ClaimId { get; set; }
    public Guid PolicyId { get; set; }
    public DateOnly ClaimDate { get; set; }
    public string IncidentDescription { get; set; } = string.Empty;
    public decimal ClaimAmount { get; set; }
    public ClaimStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
