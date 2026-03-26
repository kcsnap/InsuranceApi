using System.Net;
using System.Net.Http.Headers;
using FluentAssertions;
using InsuranceApi.Tests.Integration.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace InsuranceApi.Tests.Integration;

public class ClaimsControllerAuthTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task UpdateStatus_WithPolicyHolderRole_Returns403()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", JwtTokenFactory.PolicyHolderToken());

        var payload = new StringContent(
            """{"status":2}""",
            System.Text.Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"/api/v1/claims/{Guid.NewGuid()}/status", payload);
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateStatus_WithAdjusterRole_AttemptReturnsNotFoundForUnknownId()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", JwtTokenFactory.AdjusterToken());

        var payload = new StringContent(
            """{"status":2}""",
            System.Text.Encoding.UTF8, "application/json");

        var response = await client.PutAsync($"/api/v1/claims/{Guid.NewGuid()}/status", payload);
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SubmitClaim_WithoutToken_Returns401()
    {
        var payload = new StringContent(
            """{"policyId":"00000000-0000-0000-0000-000000000001","claimDate":"2026-01-01","incidentDescription":"Test","claimAmount":1000}""",
            System.Text.Encoding.UTF8, "application/json");

        var response = await factory.CreateClient().PostAsync("/api/v1/claims", payload);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
