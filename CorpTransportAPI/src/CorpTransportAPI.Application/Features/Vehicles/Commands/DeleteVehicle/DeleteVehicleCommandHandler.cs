using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Vehicles.Commands.DeleteVehicle;

public class DeleteVehicleCommandHandler : IRequestHandler<DeleteVehicleCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteVehicleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteVehicleCommand request, CancellationToken cancellationToken)
    {
        var vehicle = await _unitOfWork.Vehicles.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Vehicle with ID '{request.Id}' not found.");

        vehicle.SoftDelete();
        _unitOfWork.Vehicles.Update(vehicle);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
