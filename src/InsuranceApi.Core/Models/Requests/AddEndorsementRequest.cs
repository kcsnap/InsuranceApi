namespace InsuranceApi.Core.Models.Requests;

public class AddEndorsementRequest
{
    public Guid PolicyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal AdditionalPremium { get; set; }
    public DateOnly EffectiveDate { get; set; }
}
