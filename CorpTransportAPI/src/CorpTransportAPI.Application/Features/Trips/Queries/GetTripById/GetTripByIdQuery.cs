using CorpTransportAPI.Application.Features.Trips.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Queries.GetTripById;

public record GetTripByIdQuery(Guid Id) : IRequest<TripDto>;
