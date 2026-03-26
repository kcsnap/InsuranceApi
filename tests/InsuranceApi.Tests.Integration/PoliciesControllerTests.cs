using System.Net;
using System.Net.Http.Headers;
using FluentAssertions;
using InsuranceApi.Tests.Integration.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace InsuranceApi.Tests.Integration;

public class PoliciesControllerTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient CreateClient(string? token = null)
    {
        var client = factory.CreateClient();
        if (token is not null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Fact]
    public async Task GetAll_WithoutToken_Returns401()
    {
        var response = await CreateClient().GetAsync("/api/v1/policies");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAll_WithPolicyHolderToken_Returns200()
    {
        var response = await CreateClient(JwtTokenFactory.PolicyHolderToken()).GetAsync("/api/v1/policies");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_WithPolicyHolderRole_Returns403()
    {
        var client = CreateClient(JwtTokenFactory.PolicyHolderToken());
        var payload = new StringContent(
            """{"policyType":0,"holderId":"00000000-0000-0000-0000-000000000001","startDate":"2026-01-01","endDate":"2027-01-01","premiumAmount":500}""",
            System.Text.Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/v1/policies", payload);
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Create_WithUnderwriterToken_Returns201()
    {
        var client = CreateClient(JwtTokenFactory.UnderwriterToken());
        var payload = new StringContent(
            """{"policyType":0,"holderId":"00000000-0000-0000-0000-000000000001","startDate":"2026-01-01","endDate":"2027-01-01","premiumAmount":500}""",
            System.Text.Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/v1/policies", payload);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetById_NonExistentId_Returns404()
    {
        var response = await CreateClient(JwtTokenFactory.PolicyHolderToken())
            .GetAsync($"/api/v1/policies/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
