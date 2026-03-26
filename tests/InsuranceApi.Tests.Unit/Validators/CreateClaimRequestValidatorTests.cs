using FluentAssertions;
using InsuranceApi.Core.Models.Requests;
using InsuranceApi.Core.Validators;
using Xunit;

namespace InsuranceApi.Tests.Unit.Validators;

public class CreateClaimRequestValidatorTests
{
    private readonly CreateClaimRequestValidator _sut = new();

    [Fact]
    public void ValidRequest_PassesValidation()
    {
        var request = new CreateClaimRequest
        {
            PolicyId = Guid.NewGuid(),
            ClaimDate = DateOnly.FromDateTime(DateTime.UtcNow),
            IncidentDescription = "Car hit a tree.",
            ClaimAmount = 2500m
        };
        _sut.Validate(request).IsValid.Should().BeTrue();
    }

    [Fact]
    public void EmptyDescription_FailsValidation()
    {
        var request = new CreateClaimRequest { PolicyId = Guid.NewGuid(), ClaimDate = DateOnly.FromDateTime(DateTime.UtcNow), IncidentDescription = "", ClaimAmount = 100 };
        var result = _sut.Validate(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateClaimRequest.IncidentDescription));
    }

    [Fact]
    public void ZeroClaimAmount_FailsValidation()
    {
        var request = new CreateClaimRequest { PolicyId = Guid.NewGuid(), ClaimDate = DateOnly.FromDateTime(DateTime.UtcNow), IncidentDescription = "Test", ClaimAmount = 0 };
        _sut.Validate(request).IsValid.Should().BeFalse();
    }
}
