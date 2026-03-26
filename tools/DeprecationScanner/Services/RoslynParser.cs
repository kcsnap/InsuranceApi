using DeprecationScanner.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DeprecationScanner.Services;

public static class RoslynParser
{
    private const string DeprecatedAttributeName = "Deprecated";

    public static IReadOnlyList<DeprecatedEndpointInfo> ParseFile(string sourceCode, string filePath = "")
    {
        var tree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = tree.GetCompilationUnitRoot();
        var results = new List<DeprecatedEndpointInfo>();

        var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>();
        foreach (var method in methods)
        {
            var attr = FindDeprecatedAttribute(method.AttributeLists);
            if (attr is null) continue;

            var controller = method.Ancestors().OfType<ClassDeclarationSyntax>().FirstOrDefault()?.Identifier.Text ?? "Unknown";
            var route = ExtractRoute(method);
            var args = ExtractAttributeArguments(attr);

            results.Add(new DeprecatedEndpointInfo
            {
                Controller = controller,
                Action = method.Identifier.Text,
                Route = route,
                DeprecatedInVersion = args.ElementAtOrDefault(0) ?? string.Empty,
                Reason = args.ElementAtOrDefault(1) ?? string.Empty,
                ReplacedBy = args.ElementAtOrDefault(2) ?? string.Empty,
                SunsetDate = ParseSunsetDate(args)
            });
        }

        return results;
    }

    public static IReadOnlyList<DeprecatedEndpointInfo> ParseDirectory(string rootPath, IEnumerable<string> changedFiles)
    {
        var all = new List<DeprecatedEndpointInfo>();
        foreach (var file in changedFiles.Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)))
        {
            var fullPath = Path.IsPathRooted(file) ? file : Path.Combine(rootPath, file);
            if (!File.Exists(fullPath)) continue;
            var source = File.ReadAllText(fullPath);
            all.AddRange(ParseFile(source, fullPath));
        }
        return all;
    }

    private static AttributeSyntax? FindDeprecatedAttribute(SyntaxList<AttributeListSyntax> attributeLists) =>
        attributeLists
            .SelectMany(al => al.Attributes)
            .FirstOrDefault(a => a.Name.ToString().Contains(DeprecatedAttributeName));

    private static string ExtractRoute(MethodDeclarationSyntax method)
    {
        var httpAttr = method.AttributeLists
            .SelectMany(al => al.Attributes)
            .FirstOrDefault(a => a.Name.ToString().StartsWith("Http", StringComparison.OrdinalIgnoreCase));

        if (httpAttr?.ArgumentList?.Arguments.Count > 0)
            return httpAttr.ArgumentList.Arguments[0].ToString().Trim('"');

        return method.Identifier.Text;
    }

    private static List<string> ExtractAttributeArguments(AttributeSyntax attr)
    {
        if (attr.ArgumentList is null) return [];
        return attr.ArgumentList.Arguments
            .Select(a => a.Expression.ToString().Trim('"'))
            .ToList();
    }

    private static DateOnly ParseSunsetDate(List<string> args)
    {
        if (args.Count >= 6 &&
            int.TryParse(args[3], out var year) &&
            int.TryParse(args[4], out var month) &&
            int.TryParse(args[5], out var day))
        {
            return new DateOnly(year, month, day);
        }
        return DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1));
    }
}
