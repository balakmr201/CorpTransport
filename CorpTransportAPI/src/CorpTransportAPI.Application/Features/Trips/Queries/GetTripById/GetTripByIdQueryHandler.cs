using AutoMapper;
using CorpTransportAPI.Application.Features.Trips.DTOs;
using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Queries.GetTripById;

public class GetTripByIdQueryHandler : IRequestHandler<GetTripByIdQuery, TripDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetTripByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TripDto> Handle(GetTripByIdQuery request, CancellationToken cancellationToken)
    {
        var trip = await _unitOfWork.Trips.GetWithDetailsAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Trip with ID '{request.Id}' not found.");

        return _mapper.Map<TripDto>(trip);
    }
}
