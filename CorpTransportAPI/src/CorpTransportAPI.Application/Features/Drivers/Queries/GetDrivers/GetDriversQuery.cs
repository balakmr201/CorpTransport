using CorpTransportAPI.Application.Features.Drivers.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Drivers.Queries.GetDrivers;

public record GetDriversQuery : IRequest<IReadOnlyList<DriverDto>>;
