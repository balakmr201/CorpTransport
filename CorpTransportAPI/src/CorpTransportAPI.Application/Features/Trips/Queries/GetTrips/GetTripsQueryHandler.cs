using AutoMapper;
using CorpTransportAPI.Application.Features.Trips.DTOs;
using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Queries.GetTrips;

public class GetTripsQueryHandler : IRequestHandler<GetTripsQuery, IReadOnlyList<TripDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetTripsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TripDto>> Handle(GetTripsQuery request, CancellationToken cancellationToken)
    {
        var trips = await _unitOfWork.Trips.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<TripDto>>(trips);
    }
}
