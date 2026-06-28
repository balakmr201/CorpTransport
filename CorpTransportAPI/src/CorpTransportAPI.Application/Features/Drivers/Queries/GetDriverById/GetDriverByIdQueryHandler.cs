using AutoMapper;
using CorpTransportAPI.Application.Features.Drivers.DTOs;
using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Drivers.Queries.GetDriverById;

public class GetDriverByIdQueryHandler : IRequestHandler<GetDriverByIdQuery, DriverDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetDriverByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DriverDto> Handle(GetDriverByIdQuery request, CancellationToken cancellationToken)
    {
        var driver = await _unitOfWork.Drivers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Driver with ID '{request.Id}' not found.");

        return _mapper.Map<DriverDto>(driver);
    }
}
