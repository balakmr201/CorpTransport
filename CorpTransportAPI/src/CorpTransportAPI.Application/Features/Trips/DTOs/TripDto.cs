using CorpTransportAPI.Domain.Enums;

namespace CorpTransportAPI.Application.Features.Trips.DTOs;

public class TripDto
{
    public Guid Id { get; set; }
    public string Origin { get; set; } = default!;
    public string Destination { get; set; } = default!;
    public DateTime ScheduledDeparture { get; set; }
    public DateTime? ActualDeparture { get; set; }
    public DateTime? ActualArrival { get; set; }
    public int PassengerCount { get; set; }
    public TripStatus Status { get; set; }
    public string? Notes { get; set; }
    public Guid VehicleId { get; set; }
    public string? VehicleRegistration { get; set; }
    public Guid DriverId { get; set; }
    public string? DriverName { get; set; }
    public DateTime CreatedAt { get; set; }
}
