using CorpTransportAPI.Application.Features.Trips.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Queries.GetTrips;

public record GetTripsQuery : IRequest<IReadOnlyList<TripDto>>;
