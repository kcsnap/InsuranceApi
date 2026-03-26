using FluentValidation;
using InsuranceApi.Core.Models.Requests;

namespace InsuranceApi.Core.Validators;

public class CreateClaimRequestValidator : AbstractValidator<CreateClaimRequest>
{
    public CreateClaimRequestValidator()
    {
        RuleFor(x => x.PolicyId).NotEmpty();
        RuleFor(x => x.ClaimDate).NotEmpty();
        RuleFor(x => x.IncidentDescription).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.ClaimAmount).GreaterThan(0);
    }
}
