using CorpTransportAPI.Application.Features.Vehicles.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Vehicles.Queries.GetVehicles;

public record GetVehiclesQuery : IRequest<IReadOnlyList<VehicleDto>>;
