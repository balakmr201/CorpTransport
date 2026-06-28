using AutoMapper;
using CorpTransportAPI.Application.Features.Trips.DTOs;
using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Commands.UpdateTrip;

public class UpdateTripCommandHandler : IRequestHandler<UpdateTripCommand, TripDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateTripCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TripDto> Handle(UpdateTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await _unitOfWork.Trips.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Trip with ID '{request.Id}' not found.");

        trip.Update(request.Origin, request.Destination, request.ScheduledDeparture, request.PassengerCount, request.Notes);
        _unitOfWork.Trips.Update(trip);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TripDto>(trip);
    }
}
