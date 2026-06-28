using CorpTransportAPI.Application.Features.Vehicles.DTOs;
using CorpTransportAPI.Domain.Enums;
using MediatR;

namespace CorpTransportAPI.Application.Features.Vehicles.Commands.CreateVehicle;

public record CreateVehicleCommand(
    string RegistrationNumber,
    string Make,
    string Model,
    int Year,
    int Capacity,
    VehicleType Type
) : IRequest<VehicleDto>;
