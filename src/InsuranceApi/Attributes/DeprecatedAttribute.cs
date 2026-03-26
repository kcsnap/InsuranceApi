namespace InsuranceApi.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
public sealed class DeprecatedAttribute : Attribute
{
    public string DeprecatedInVersion { get; }
    public string ReplacedBy { get; }
    public DateOnly SunsetDate { get; }
    public string Reason { get; }

    public DeprecatedAttribute(string deprecatedInVersion, string reason, string replacedBy, int sunsetYear, int sunsetMonth, int sunsetDay)
    {
        DeprecatedInVersion = deprecatedInVersion;
        Reason = reason;
        ReplacedBy = replacedBy;
        SunsetDate = new DateOnly(sunsetYear, sunsetMonth, sunsetDay);
    }
}
