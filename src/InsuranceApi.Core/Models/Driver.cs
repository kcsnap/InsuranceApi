namespace InsuranceApi.Core.Models;

public class Driver
{
    public Guid DriverId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string LicenceNumber { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public int RiskScore { get; set; }
    public List<Guid> LinkedPolicyIds { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }
}
