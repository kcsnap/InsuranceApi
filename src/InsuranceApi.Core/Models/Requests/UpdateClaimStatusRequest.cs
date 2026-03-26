using InsuranceApi.Core.Enums;

namespace InsuranceApi.Core.Models.Requests;

public class UpdateClaimStatusRequest
{
    public ClaimStatus Status { get; set; }
    public string? Notes { get; set; }
}
