using CorpTransportAPI.Domain.Enums;

namespace CorpTransportAPI.Application.Features.Drivers.DTOs;

public class DriverDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string LicenseNumber { get; set; } = default!;
    public DateTime LicenseExpiry { get; set; }
    public DriverStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
