namespace InsuranceApi.Core.Models.Requests;

public class TriggerRenewalRequest
{
    public Guid PolicyId { get; set; }
    public decimal RenewalPremium { get; set; }
    public DateOnly OfferDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
}
