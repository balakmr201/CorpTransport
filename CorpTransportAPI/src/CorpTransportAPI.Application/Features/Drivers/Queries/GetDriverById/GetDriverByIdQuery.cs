using CorpTransportAPI.Application.Features.Drivers.DTOs;
using MediatR;

namespace CorpTransportAPI.Application.Features.Drivers.Queries.GetDriverById;

public record GetDriverByIdQuery(Guid Id) : IRequest<DriverDto>;
