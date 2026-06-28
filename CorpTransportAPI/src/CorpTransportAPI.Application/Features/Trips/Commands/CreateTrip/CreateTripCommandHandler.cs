using AutoMapper;
using CorpTransportAPI.Application.Features.Trips.DTOs;
using CorpTransportAPI.Domain.Entities;
using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Commands.CreateTrip;

public class CreateTripCommandHandler : IRequestHandler<CreateTripCommand, TripDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateTripCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TripDto> Handle(CreateTripCommand request, CancellationToken cancellationToken)
    {
        var vehicleExists = await _unitOfWork.Vehicles.ExistsAsync(request.VehicleId, cancellationToken);
        if (!vehicleExists)
            throw new KeyNotFoundException($"Vehicle with ID '{request.VehicleId}' not found.");

        var driverExists = await _unitOfWork.Drivers.ExistsAsync(request.DriverId, cancellationToken);
        if (!driverExists)
            throw new KeyNotFoundException($"Driver with ID '{request.DriverId}' not found.");

        var trip = Trip.Create(
            request.Origin,
            request.Destination,
            request.ScheduledDeparture,
            request.PassengerCount,
            request.VehicleId,
            request.DriverId,
            request.Notes);

        await _unitOfWork.Trips.AddAsync(trip, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TripDto>(trip);
    }
}
