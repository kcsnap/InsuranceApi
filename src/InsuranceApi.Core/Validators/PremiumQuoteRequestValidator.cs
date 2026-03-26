using FluentValidation;
using InsuranceApi.Core.Models.Requests;

namespace InsuranceApi.Core.Validators;

public class PremiumQuoteRequestValidator : AbstractValidator<PremiumQuoteRequest>
{
    public PremiumQuoteRequestValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.DriverAge).InclusiveBetween(17, 100);
        RuleFor(x => x.ClaimsInLastFiveYears).GreaterThanOrEqualTo(0);
        RuleFor(x => x.VehicleValue).GreaterThan(0);
    }
}
