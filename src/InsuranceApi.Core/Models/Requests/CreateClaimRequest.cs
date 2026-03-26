namespace InsuranceApi.Core.Models.Requests;

public class CreateClaimRequest
{
    public Guid PolicyId { get; set; }
    public DateOnly ClaimDate { get; set; }
    public string IncidentDescription { get; set; } = string.Empty;
    public decimal ClaimAmount { get; set; }
}
