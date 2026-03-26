using InsuranceApi.Core.Enums;

namespace InsuranceApi.Core.Models;

public class Premium
{
    public Guid PremiumId { get; set; }
    public Guid PolicyId { get; set; }
    public decimal Amount { get; set; }
    public PremiumFrequency Frequency { get; set; }
    public DateOnly NextDueDate { get; set; }
    public decimal RiskLoading { get; set; }
    public decimal BaseAmount { get; set; }
}
