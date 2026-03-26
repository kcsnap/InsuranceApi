using FluentAssertions;
using InsuranceApi.Attributes;
using InsuranceApi.Middleware;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace InsuranceApi.Tests.Unit.Middleware;

public class DeprecationHeaderMiddlewareTests
{
    [Fact]
    public async Task Invoke_WithDeprecatedAttributeOnEndpoint_AddsHeaders()
    {
        var context = new DefaultHttpContext();
        var deprecated = new DeprecatedAttribute("1.0", "Old endpoint.", "/api/v1/new", 2026, 12, 31);

        var endpoint = new Endpoint(
            _ => Task.CompletedTask,
            new EndpointMetadataCollection(deprecated),
            "Test");

        context.SetEndpoint(endpoint);

        var middleware = new DeprecationHeaderMiddleware(_ => Task.CompletedTask);
        await middleware.InvokeAsync(context);

        context.Response.Headers.Should().ContainKey("Deprecation");
        context.Response.Headers["Deprecation"].ToString().Should().Be("true");
        context.Response.Headers.Should().ContainKey("Sunset");
        context.Response.Headers["Sunset"].ToString().Should().Be("2026-12-31");
        context.Response.Headers.Should().ContainKey("Link");
    }

    [Fact]
    public async Task Invoke_WithoutDeprecatedAttribute_DoesNotAddHeaders()
    {
        var context = new DefaultHttpContext();
        var endpoint = new Endpoint(_ => Task.CompletedTask, new EndpointMetadataCollection(), "Test");
        context.SetEndpoint(endpoint);

        var middleware = new DeprecationHeaderMiddleware(_ => Task.CompletedTask);
        await middleware.InvokeAsync(context);

        context.Response.Headers.Should().NotContainKey("Deprecation");
        context.Response.Headers.Should().NotContainKey("Sunset");
    }

    [Fact]
    public async Task Invoke_WithNoEndpoint_DoesNotAddHeaders()
    {
        var context = new DefaultHttpContext();
        var middleware = new DeprecationHeaderMiddleware(_ => Task.CompletedTask);
        await middleware.InvokeAsync(context);

        context.Response.Headers.Should().NotContainKey("Deprecation");
    }
}
