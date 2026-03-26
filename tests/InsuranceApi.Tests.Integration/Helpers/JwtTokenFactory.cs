using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace InsuranceApi.Tests.Integration.Helpers;

public static class JwtTokenFactory
{
    private const string Key = "InsuranceApiDevSecretKey-ChangeInProduction-32chars!";
    private const string Issuer = "InsuranceApi";
    private const string Audience = "InsuranceApiClients";

    public static string CreateToken(string role, string subject = "test-user")
    {
        var claims = new[]
        {
            new Claim("role", role),
            new Claim(JwtRegisteredClaimNames.Sub, subject),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public static string PolicyHolderToken() => CreateToken("policyholder");
    public static string AdjusterToken() => CreateToken("adjuster");
    public static string UnderwriterToken() => CreateToken("underwriter");
    public static string AdminToken() => CreateToken("admin");
}
