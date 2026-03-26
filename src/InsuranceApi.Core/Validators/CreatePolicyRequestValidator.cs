using FluentValidation;
using InsuranceApi.Core.Models.Requests;

namespace InsuranceApi.Core.Validators;

public class CreatePolicyRequestValidator : AbstractValidator<CreatePolicyRequest>
{
    public CreatePolicyRequestValidator()
    {
        RuleFor(x => x.HolderId).NotEmpty();
        RuleFor(x => x.PremiumAmount).GreaterThan(0);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate)
            .NotEmpty()
            .GreaterThan(x => x.StartDate).WithMessage("EndDate must be after StartDate.");
    }
}
