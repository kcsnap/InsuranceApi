using System.Net.Http.Headers;
using FluentAssertions;
using InsuranceApi.Tests.Integration.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace InsuranceApi.Tests.Integration;

public class DeprecationHeaderTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task DeprecatedEndpoint_ReturnsDeprecationHeader()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", JwtTokenFactory.PolicyHolderToken());

        var response = await client.GetAsync("/api/v1/drivers/00000000-0000-0000-0000-000000000001/risk");

        response.Headers.Should().ContainKey("Deprecation");
        response.Headers.GetValues("Deprecation").First().Should().Be("true");
    }

    [Fact]
    public async Task DeprecatedEndpoint_ReturnsSunsetHeader()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", JwtTokenFactory.PolicyHolderToken());

        var response = await client.GetAsync("/api/v1/drivers/00000000-0000-0000-0000-000000000001/risk");

        response.Headers.Should().ContainKey("Sunset");
        response.Headers.GetValues("Sunset").First().Should().Be("2026-06-30");
    }

    [Fact]
    public async Task DeprecatedEndpoint_ReturnsLinkHeader()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", JwtTokenFactory.PolicyHolderToken());

        var response = await client.GetAsync("/api/v1/drivers/00000000-0000-0000-0000-000000000001/risk");

        response.Headers.Should().ContainKey("Link");
    }

    [Fact]
    public async Task NonDeprecatedEndpoint_DoesNotReturnDeprecationHeader()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", JwtTokenFactory.PolicyHolderToken());

        var response = await client.GetAsync("/api/v1/policies");

        response.Headers.Should().NotContainKey("Deprecation");
    }
}
