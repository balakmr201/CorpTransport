using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Commands.DeleteTrip;

public record DeleteTripCommand(Guid Id) : IRequest;
