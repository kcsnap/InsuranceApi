using InsuranceApi.Core.Enums;

namespace InsuranceApi.Core.Models;

public class Renewal
{
    public Guid RenewalId { get; set; }
    public Guid PolicyId { get; set; }
    public RenewalStatus Status { get; set; }
    public DateOnly OfferDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public decimal RenewalPremium { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
