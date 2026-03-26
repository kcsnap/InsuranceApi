using DeprecationScanner.Services;
using FluentAssertions;
using Xunit;

namespace DeprecationScanner.Tests;

public class RoslynParserTests
{
    private const string DeprecatedSource = """
        using InsuranceApi.Attributes;
        using Microsoft.AspNetCore.Mvc;

        namespace InsuranceApi.Controllers;

        public class TestController
        {
            [HttpGet("legacy")]
            [Deprecated("1.0", "Old endpoint no longer supported.", "/api/v1/new", 2026, 6, 30)]
            public IActionResult LegacyEndpoint() => Ok();

            [HttpGet("current")]
            public IActionResult CurrentEndpoint() => Ok();
        }
        """;

    private const string NoDeprecationsSource = """
        using Microsoft.AspNetCore.Mvc;

        namespace InsuranceApi.Controllers;

        public class CleanController
        {
            [HttpGet("active")]
            public IActionResult ActiveEndpoint() => Ok();
        }
        """;

    [Fact]
    public void ParseFile_WithDeprecatedMethod_ReturnsEndpointInfo()
    {
        var results = RoslynParser.ParseFile(DeprecatedSource);

        results.Should().HaveCount(1);
        results[0].Controller.Should().Be("TestController");
        results[0].Action.Should().Be("LegacyEndpoint");
        results[0].SunsetDate.Should().Be(new DateOnly(2026, 6, 30));
    }

    [Fact]
    public void ParseFile_WithNoDeprecatedMethods_ReturnsEmpty()
    {
        var results = RoslynParser.ParseFile(NoDeprecationsSource);
        results.Should().BeEmpty();
    }

    [Fact]
    public void ParseFile_ExtractsReasonAndReplacedBy()
    {
        var results = RoslynParser.ParseFile(DeprecatedSource);
        results[0].Reason.Should().Contain("Old endpoint");
        results[0].ReplacedBy.Should().Contain("/api/v1/new");
    }

    [Fact]
    public void ParseFile_WithMultipleDeprecatedMethods_ReturnsAll()
    {
        var source = """
            public class MultiController
            {
                [Deprecated("1.0", "Reason A", "/new-a", 2026, 6, 30)]
                public void MethodA() {}

                [Deprecated("1.0", "Reason B", "/new-b", 2026, 12, 31)]
                public void MethodB() {}

                public void ActiveMethod() {}
            }
            """;

        var results = RoslynParser.ParseFile(source);
        results.Should().HaveCount(2);
    }

    [Fact]
    public void ParseFile_EmptySource_ReturnsEmpty()
    {
        var results = RoslynParser.ParseFile(string.Empty);
        results.Should().BeEmpty();
    }
}
