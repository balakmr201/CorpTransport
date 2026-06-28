using CorpTransportAPI.Domain.Common;
using CorpTransportAPI.Domain.Enums;

namespace CorpTransportAPI.Domain.Entities;

public class Trip : BaseEntity
{
    public string Origin { get; private set; } = default!;
    public string Destination { get; private set; } = default!;
    public DateTime ScheduledDeparture { get; private set; }
    public DateTime? ActualDeparture { get; private set; }
    public DateTime? ActualArrival { get; private set; }
    public int PassengerCount { get; private set; }
    public TripStatus Status { get; private set; }
    public string? Notes { get; private set; }

    public Guid VehicleId { get; private set; }
    public Vehicle Vehicle { get; private set; } = default!;

    public Guid DriverId { get; private set; }
    public Driver Driver { get; private set; } = default!;

    private Trip() { }

    public static Trip Create(
        string origin,
        string destination,
        DateTime scheduledDeparture,
        int passengerCount,
        Guid vehicleId,
        Guid driverId,
        string? notes = null)
    {
        return new Trip
        {
            Origin = origin,
            Destination = destination,
            ScheduledDeparture = scheduledDeparture,
            PassengerCount = passengerCount,
            VehicleId = vehicleId,
            DriverId = driverId,
            Notes = notes,
            Status = TripStatus.Scheduled
        };
    }

    public void Start()
    {
        Status = TripStatus.InProgress;
        ActualDeparture = DateTime.UtcNow;
        MarkAsUpdated();
    }

    public void Complete()
    {
        Status = TripStatus.Completed;
        ActualArrival = DateTime.UtcNow;
        MarkAsUpdated();
    }

    public void Cancel()
    {
        Status = TripStatus.Cancelled;
        MarkAsUpdated();
    }

    public void Update(string origin, string destination, DateTime scheduledDeparture, int passengerCount, string? notes)
    {
        Origin = origin;
        Destination = destination;
        ScheduledDeparture = scheduledDeparture;
        PassengerCount = passengerCount;
        Notes = notes;
        MarkAsUpdated();
    }
}
