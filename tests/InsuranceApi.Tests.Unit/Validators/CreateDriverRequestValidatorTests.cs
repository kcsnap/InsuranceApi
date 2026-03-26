using FluentAssertions;
using InsuranceApi.Core.Models.Requests;
using InsuranceApi.Core.Validators;
using Xunit;

namespace InsuranceApi.Tests.Unit.Validators;

public class CreateDriverRequestValidatorTests
{
    private readonly CreateDriverRequestValidator _sut = new();

    private static CreateDriverRequest ValidRequest() => new()
    {
        FirstName = "Jane",
        LastName = "Smith",
        LicenceNumber = "AB123456CD",
        DateOfBirth = new DateOnly(1990, 1, 1)
    };

    [Fact]
    public void ValidRequest_PassesValidation()
    {
        var result = _sut.Validate(ValidRequest());
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("12345678")]
    [InlineData("")]
    public void InvalidLicenceFormat_FailsValidation(string licence)
    {
        var request = ValidRequest();
        request.LicenceNumber = licence;
        var result = _sut.Validate(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateDriverRequest.LicenceNumber));
    }

    [Fact]
    public void DriverUnder17_FailsValidation()
    {
        var request = ValidRequest();
        request.DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));
        var result = _sut.Validate(request);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateDriverRequest.DateOfBirth));
    }

    [Fact]
    public void EmptyFirstName_FailsValidation()
    {
        var request = ValidRequest();
        request.FirstName = string.Empty;
        var result = _sut.Validate(request);
        result.IsValid.Should().BeFalse();
    }
}
