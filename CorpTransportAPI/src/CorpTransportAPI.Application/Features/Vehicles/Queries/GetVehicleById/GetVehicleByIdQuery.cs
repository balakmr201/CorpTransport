using CorpTransportAPI.Application.Features.Vehicles.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Vehicles.Queries.GetVehicleById;

public record GetVehicleByIdQuery(Guid Id) : IRequest<VehicleDto>;
