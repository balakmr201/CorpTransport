using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Trips.Commands.DeleteTrip;

public class DeleteTripCommandHandler : IRequestHandler<DeleteTripCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTripCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await _unitOfWork.Trips.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Trip with ID '{request.Id}' not found.");

        trip.Cancel();
        _unitOfWork.Trips.Update(trip);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
