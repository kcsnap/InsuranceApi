namespace DeprecationScanner.Models;

public class DeprecatedEndpointInfo
{
    public string Controller { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public string DeprecatedInVersion { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string ReplacedBy { get; set; } = string.Empty;
    public DateOnly SunsetDate { get; set; }
}
