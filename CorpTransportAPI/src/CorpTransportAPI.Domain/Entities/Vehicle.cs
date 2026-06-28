using CorpTransportAPI.Domain.Common;
using CorpTransportAPI.Domain.Enums;

namespace CorpTransportAPI.Domain.Entities;

public class Vehicle : BaseEntity
{
    public string RegistrationNumber { get; private set; } = default!;
    public string Make { get; private set; } = default!;
    public string Model { get; private set; } = default!;
    public int Year { get; private set; }
    public int Capacity { get; private set; }
    public VehicleType Type { get; private set; }
    public VehicleStatus Status { get; private set; }
    public string? Notes { get; private set; }

    public ICollection<Trip> Trips { get; private set; } = new List<Trip>();

    private Vehicle() { }

    public static Vehicle Create(
        string registrationNumber,
        string make,
        string model,
        int year,
        int capacity,
        VehicleType type)
    {
        return new Vehicle
        {
            RegistrationNumber = registrationNumber,
            Make = make,
            Model = model,
            Year = year,
            Capacity = capacity,
            Type = type,
            Status = VehicleStatus.Available
        };
    }

    public void Update(string make, string model, int capacity, VehicleType type, string? notes)
    {
        Make = make;
        Model = model;
        Capacity = capacity;
        Type = type;
        Notes = notes;
        MarkAsUpdated();
    }

    public void SetStatus(VehicleStatus status)
    {
        Status = status;
        MarkAsUpdated();
    }
}
