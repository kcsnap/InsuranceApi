using FluentAssertions;
using InsuranceApi.Core.Enums;
using InsuranceApi.Core.Models.Requests;
using InsuranceApi.Core.Validators;
using Xunit;

namespace InsuranceApi.Tests.Unit.Validators;

public class CreatePolicyRequestValidatorTests
{
    private readonly CreatePolicyRequestValidator _sut = new();

    [Fact]
    public void ValidRequest_PassesValidation()
    {
        var request = new CreatePolicyRequest
        {
            PolicyType = PolicyType.Auto,
            HolderId = Guid.NewGuid(),
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
            PremiumAmount = 500m
        };

        var result = _sut.Validate(request);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void EmptyHolderId_FailsValidation()
    {
        var request = new CreatePolicyRequest { HolderId = Guid.Empty, PremiumAmount = 100, StartDate = DateOnly.FromDateTime(DateTime.UtcNow), EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)) };
        var result = _sut.Validate(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreatePolicyRequest.HolderId));
    }

    [Fact]
    public void NegativePremium_FailsValidation()
    {
        var request = new CreatePolicyRequest { HolderId = Guid.NewGuid(), PremiumAmount = -100, StartDate = DateOnly.FromDateTime(DateTime.UtcNow), EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)) };
        var result = _sut.Validate(request);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void EndDateBeforeStartDate_FailsValidation()
    {
        var request = new CreatePolicyRequest
        {
            HolderId = Guid.NewGuid(),
            PremiumAmount = 100,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow)
        };
        var result = _sut.Validate(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreatePolicyRequest.EndDate));
    }
}
