using InsuranceApi.Core.Enums;

namespace InsuranceApi.Core.Models;

public class Coverage
{
    public Guid CoverageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public PolicyType ApplicablePolicyType { get; set; }
    public decimal MinimumLimit { get; set; }
    public decimal MaximumLimit { get; set; }
    public decimal BasePremiumRate { get; set; }
}
