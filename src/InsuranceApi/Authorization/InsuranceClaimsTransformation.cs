using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace InsuranceApi.Authorization;

public class InsuranceClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var identity = (ClaimsIdentity)principal.Identity!;
        var role = identity.FindFirst(InsuranceClaims.Role)?.Value;

        var riskTier = role switch
        {
            InsuranceClaims.RoleAdmin => "internal",
            InsuranceClaims.RoleUnderwriter => "elevated",
            InsuranceClaims.RoleClaimsAdjuster => "standard",
            _ => "basic"
        };

        if (!identity.HasClaim(c => c.Type == "risk_tier"))
            identity.AddClaim(new Claim("risk_tier", riskTier));

        return Task.FromResult(principal);
    }
}
