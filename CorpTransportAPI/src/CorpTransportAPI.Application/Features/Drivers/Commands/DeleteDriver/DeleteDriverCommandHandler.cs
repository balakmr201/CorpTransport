using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Drivers.Commands.DeleteDriver;

public class DeleteDriverCommandHandler : IRequestHandler<DeleteDriverCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteDriverCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await _unitOfWork.Drivers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Driver with ID '{request.Id}' not found.");

        driver.SoftDelete();
        _unitOfWork.Drivers.Update(driver);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
