using CorpTransportAPI.Application.Features.Trips.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Commands.CreateTrip;

public record CreateTripCommand(
    string Origin,
    string Destination,
    DateTime ScheduledDeparture,
    int PassengerCount,
    Guid VehicleId,
    Guid DriverId,
    string? Notes
) : IRequest<TripDto>;
