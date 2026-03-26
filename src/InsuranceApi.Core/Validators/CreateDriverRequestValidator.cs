using FluentValidation;
using InsuranceApi.Core.Models.Requests;

namespace InsuranceApi.Core.Validators;

public class CreateDriverRequestValidator : AbstractValidator<CreateDriverRequest>
{
    private static readonly System.Text.RegularExpressions.Regex LicencePattern =
        new(@"^[A-Z]{2}\d{6}[A-Z]{2}$", System.Text.RegularExpressions.RegexOptions.Compiled);

    public CreateDriverRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LicenceNumber)
            .NotEmpty()
            .Matches(LicencePattern)
            .WithMessage("Licence number must be in format: AB123456CD");
        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .Must(dob => dob <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-17)))
            .WithMessage("Driver must be at least 17 years old.");
    }
}
