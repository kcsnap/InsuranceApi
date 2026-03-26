using System.Security.Claims;
using FluentAssertions;
using InsuranceApi.Authorization;
using Xunit;

namespace InsuranceApi.Tests.Unit.Authorization;

public class InsuranceClaimsTransformationTests
{
    private readonly InsuranceClaimsTransformation _sut = new();

    private static ClaimsPrincipal BuildPrincipal(string role)
    {
        var identity = new ClaimsIdentity([new Claim("role", role)], "test");
        return new ClaimsPrincipal(identity);
    }

    [Theory]
    [InlineData("admin", "internal")]
    [InlineData("underwriter", "elevated")]
    [InlineData("adjuster", "standard")]
    [InlineData("policyholder", "basic")]
    [InlineData("unknown", "basic")]
    public async Task TransformAsync_AddsCorrectRiskTierClaim(string role, string expectedTier)
    {
        var principal = BuildPrincipal(role);
        var result = await _sut.TransformAsync(principal);

        var riskTier = result.FindFirstValue("risk_tier");
        riskTier.Should().Be(expectedTier);
    }

    [Fact]
    public async Task TransformAsync_DoesNotDuplicateRiskTierClaim()
    {
        var identity = new ClaimsIdentity([new Claim("role", "admin"), new Claim("risk_tier", "internal")], "test");
        var principal = new ClaimsPrincipal(identity);

        var result = await _sut.TransformAsync(principal);
        result.FindAll("risk_tier").Should().HaveCount(1);
    }
}
