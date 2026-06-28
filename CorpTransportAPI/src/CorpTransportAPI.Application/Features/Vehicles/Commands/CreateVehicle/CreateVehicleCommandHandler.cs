using AutoMapper;
using CorpTransportAPI.Application.Features.Vehicles.DTOs;
using CorpTransportAPI.Domain.Entities;
using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Vehicles.Commands.CreateVehicle;

public class CreateVehicleCommandHandler : IRequestHandler<CreateVehicleCommand, VehicleDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateVehicleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<VehicleDto> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Vehicles.GetByRegistrationNumberAsync(request.RegistrationNumber, cancellationToken);
        if (existing != null)
            throw new InvalidOperationException($"Vehicle with registration '{request.RegistrationNumber}' already exists.");

        var vehicle = Vehicle.Create(
            request.RegistrationNumber,
            request.Make,
            request.Model,
            request.Year,
            request.Capacity,
            request.Type);

        await _unitOfWork.Vehicles.AddAsync(vehicle, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<VehicleDto>(vehicle);
    }
}
