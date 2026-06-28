using AutoMapper;
using CorpTransportAPI.Application.Features.Drivers.DTOs;
using CorpTransportAPI.Domain.Interfaces;
using MediatR;

namespace CorpTransportAPI.Application.Features.Drivers.Commands.UpdateDriver;

public class UpdateDriverCommandHandler : IRequestHandler<UpdateDriverCommand, DriverDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateDriverCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<DriverDto> Handle(UpdateDriverCommand request, CancellationToken cancellationToken)
    {
        var driver = await _unitOfWork.Drivers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Driver with ID '{request.Id}' not found.");

        driver.Update(request.FirstName, request.LastName, request.Email, request.Phone, request.LicenseExpiry);
        _unitOfWork.Drivers.Update(driver);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<DriverDto>(driver);
    }
}
