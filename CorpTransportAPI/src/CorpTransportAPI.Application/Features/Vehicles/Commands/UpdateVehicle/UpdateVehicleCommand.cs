using CorpTransportAPI.Application.Features.Vehicles.DTOs;
using CorpTransportAPI.Domain.Enums;
using MediatR;

namespace CorpTransportAPI.Application.Features.Vehicles.Commands.UpdateVehicle;

public record UpdateVehicleCommand(
    Guid Id,
    string Make,
    string Model,
    int Capacity,
    VehicleType Type,
    string? Notes
) : IRequest<VehicleDto>;
