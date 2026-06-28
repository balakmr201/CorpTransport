using CorpTransportAPI.Application.Features.Drivers.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Drivers.Commands.CreateDriver;

public record CreateDriverCommand(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string LicenseNumber,
    DateTime LicenseExpiry
) : IRequest<DriverDto>;
