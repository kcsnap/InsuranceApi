using InsuranceApi.Core.Enums;

namespace InsuranceApi.Core.Models.Requests;

public class CreatePolicyRequest
{
    public PolicyType PolicyType { get; set; }
    public Guid HolderId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal PremiumAmount { get; set; }
}
