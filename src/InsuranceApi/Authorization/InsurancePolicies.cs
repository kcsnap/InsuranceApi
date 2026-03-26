namespace InsuranceApi.Authorization;

public static class InsurancePolicies
{
    public const string PolicyHolder = "PolicyHolder";
    public const string ClaimsAdjuster = "ClaimsAdjuster";
    public const string Underwriter = "Underwriter";
    public const string AdminOnly = "AdminOnly";
}

public static class InsuranceClaims
{
    public const string Role = "role";
    public const string RolePolicyHolder = "policyholder";
    public const string RoleClaimsAdjuster = "adjuster";
    public const string RoleUnderwriter = "underwriter";
    public const string RoleAdmin = "admin";
}
