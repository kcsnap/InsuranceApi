using InsuranceApi.Core.Enums;

namespace InsuranceApi.Core.Models.Requests;

public class PremiumQuoteRequest
{
    public PolicyType PolicyType { get; set; }
    public Guid CustomerId { get; set; }
    public int DriverAge { get; set; }
    public int ClaimsInLastFiveYears { get; set; }
    public decimal VehicleValue { get; set; }
    public PremiumFrequency Frequency { get; set; }
}
