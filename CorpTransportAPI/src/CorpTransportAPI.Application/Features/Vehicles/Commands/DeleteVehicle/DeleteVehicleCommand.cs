using MediatR;

namespace CorpTransportAPI.Application.Features.Vehicles.Commands.DeleteVehicle;

public record DeleteVehicleCommand(Guid Id) : IRequest;
