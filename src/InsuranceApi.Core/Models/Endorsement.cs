namespace InsuranceApi.Core.Models;

public class Endorsement
{
    public Guid EndorsementId { get; set; }
    public Guid PolicyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal AdditionalPremium { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public bool IsActive { get; set; }
}
