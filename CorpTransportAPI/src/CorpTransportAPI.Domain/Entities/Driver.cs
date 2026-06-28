using CorpTransportAPI.Domain.Common;
using CorpTransportAPI.Domain.Enums;

namespace CorpTransportAPI.Domain.Entities;

public class Driver : BaseEntity
{
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string Phone { get; private set; } = default!;
    public string LicenseNumber { get; private set; } = default!;
    public DateTime LicenseExpiry { get; private set; }
    public DriverStatus Status { get; private set; }

    public ICollection<Trip> Trips { get; private set; } = new List<Trip>();

    public string FullName => $"{FirstName} {LastName}";

    private Driver() { }

    public static Driver Create(
        string firstName,
        string lastName,
        string email,
        string phone,
        string licenseNumber,
        DateTime licenseExpiry)
    {
        return new Driver
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Phone = phone,
            LicenseNumber = licenseNumber,
            LicenseExpiry = licenseExpiry,
            Status = DriverStatus.Available
        };
    }

    public void Update(string firstName, string lastName, string email, string phone, DateTime licenseExpiry)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        LicenseExpiry = licenseExpiry;
        MarkAsUpdated();
    }

    public void SetStatus(DriverStatus status)
    {
        Status = status;
        MarkAsUpdated();
    }
}
