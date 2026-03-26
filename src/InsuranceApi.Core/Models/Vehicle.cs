namespace InsuranceApi.Core.Models;

public class Vehicle
{
    public Guid VehicleId { get; set; }
    public Guid PolicyId { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string RegistrationPlate { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
