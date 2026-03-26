using DeprecationScanner.Models;
using System.Text;

namespace DeprecationScanner.Services;

public static class EmailComposer
{
    public static string ComposeHtml(IReadOnlyList<DeprecatedEndpointInfo> endpoints, string buildId, string branch)
    {
        var sb = new StringBuilder();

        sb.AppendLine("<!DOCTYPE html><html><head><style>");
        sb.AppendLine("body { font-family: Arial, sans-serif; color: #333; }");
        sb.AppendLine("table { border-collapse: collapse; width: 100%; }");
        sb.AppendLine("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
        sb.AppendLine("th { background-color: #c0392b; color: white; }");
        sb.AppendLine("tr:nth-child(even) { background-color: #f9f9f9; }");
        sb.AppendLine(".header { background-color: #2c3e50; color: white; padding: 16px; }");
        sb.AppendLine(".footer { color: #888; font-size: 12px; margin-top: 16px; }");
        sb.AppendLine("</style></head><body>");

        sb.AppendLine($"<div class=\"header\"><h2>API Deprecation Notice</h2><p>Build: {buildId} | Branch: {branch}</p></div>");
        sb.AppendLine("<p>The following API endpoints have been marked as <strong>deprecated</strong> in this build and will be removed on their sunset date.</p>");

        sb.AppendLine("<table><thead><tr>");
        sb.AppendLine("<th>Controller</th><th>Action</th><th>Route</th><th>Deprecated Version</th><th>Sunset Date</th><th>Replaced By</th><th>Reason</th>");
        sb.AppendLine("</tr></thead><tbody>");

        foreach (var e in endpoints)
        {
            sb.AppendLine("<tr>");
            sb.AppendLine($"<td>{e.Controller}</td>");
            sb.AppendLine($"<td>{e.Action}</td>");
            sb.AppendLine($"<td><code>{e.Route}</code></td>");
            sb.AppendLine($"<td>{e.DeprecatedInVersion}</td>");
            sb.AppendLine($"<td><strong>{e.SunsetDate:yyyy-MM-dd}</strong></td>");
            sb.AppendLine($"<td>{e.ReplacedBy}</td>");
            sb.AppendLine($"<td>{e.Reason}</td>");
            sb.AppendLine("</tr>");
        }

        sb.AppendLine("</tbody></table>");
        sb.AppendLine("<p class=\"footer\">This notification was generated automatically by the Insurance API deprecation scanner pipeline step.</p>");
        sb.AppendLine("</body></html>");

        return sb.ToString();
    }

    public static string ComposeSubject(IReadOnlyList<DeprecatedEndpointInfo> endpoints) =>
        $"[API Deprecation Notice] {endpoints.Count} endpoint(s) deprecated — earliest sunset {endpoints.Min(e => e.SunsetDate):yyyy-MM-dd}";
}
