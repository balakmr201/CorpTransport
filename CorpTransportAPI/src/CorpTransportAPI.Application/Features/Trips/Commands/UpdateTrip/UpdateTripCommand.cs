using CorpTransportAPI.Application.Features.Trips.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Commands.UpdateTrip;

public record UpdateTripCommand(
    Guid Id,
    string Origin,
    string Destination,
    DateTime ScheduledDeparture,
    int PassengerCount,
    string? Notes
) : IRequest<TripDto>;
