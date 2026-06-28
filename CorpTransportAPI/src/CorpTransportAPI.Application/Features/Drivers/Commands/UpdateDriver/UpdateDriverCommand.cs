using CorpTransportAPI.Application.Features.Drivers.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Drivers.Commands.UpdateDriver;

public record UpdateDriverCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    DateTime LicenseExpiry
) : IRequest<DriverDto>;
