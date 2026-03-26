namespace InsuranceApi.Core.Models.Requests;

public class CreateDriverRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string LicenceNumber { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public Guid? LinkedPolicyId { get; set; }
}
