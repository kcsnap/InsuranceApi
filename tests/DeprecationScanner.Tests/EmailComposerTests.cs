using DeprecationScanner.Models;
using DeprecationScanner.Services;
using FluentAssertions;
using Xunit;

namespace DeprecationScanner.Tests;

public class EmailComposerTests
{
    private static readonly IReadOnlyList<DeprecatedEndpointInfo> SampleEndpoints =
    [
        new DeprecatedEndpointInfo
        {
            Controller = "DriversController",
            Action = "GetRiskAssessment",
            Route = "drivers/{id}/risk",
            DeprecatedInVersion = "1.0",
            SunsetDate = new DateOnly(2026, 6, 30),
            ReplacedBy = "/api/v1/premiums",
            Reason = "Moved to premiums endpoint."
        }
    ];

    [Fact]
    public void ComposeHtml_ContainsControllerName()
    {
        var html = EmailComposer.ComposeHtml(SampleEndpoints, "build-001", "main");
        html.Should().Contain("DriversController");
    }

    [Fact]
    public void ComposeHtml_ContainsSunsetDate()
    {
        var html = EmailComposer.ComposeHtml(SampleEndpoints, "build-001", "main");
        html.Should().Contain("2026-06-30");
    }

    [Fact]
    public void ComposeHtml_ContainsReplacedByLink()
    {
        var html = EmailComposer.ComposeHtml(SampleEndpoints, "build-001", "main");
        html.Should().Contain("/api/v1/premiums");
    }

    [Fact]
    public void ComposeHtml_ContainsBuildId()
    {
        var html = EmailComposer.ComposeHtml(SampleEndpoints, "build-42", "feature/test");
        html.Should().Contain("build-42");
        html.Should().Contain("feature/test");
    }

    [Fact]
    public void ComposeSubject_IncludesCount()
    {
        var subject = EmailComposer.ComposeSubject(SampleEndpoints);
        subject.Should().Contain("1");
        subject.Should().Contain("deprecated");
    }

    [Fact]
    public void ComposeSubject_IncludesEarliestSunsetDate()
    {
        var subject = EmailComposer.ComposeSubject(SampleEndpoints);
        subject.Should().Contain("2026-06-30");
    }
}
