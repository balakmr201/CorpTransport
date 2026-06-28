using FluentValidation;

namespace CorpTransportAPI.Application.Features.Trips.Commands.CreateTrip;

public class CreateTripCommandValidator : AbstractValidator<CreateTripCommand>
{
    public CreateTripCommandValidator()
    {
        RuleFor(x => x.Origin).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Destination).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ScheduledDeparture).GreaterThan(DateTime.UtcNow).WithMessage("Departure must be in the future.");
        RuleFor(x => x.PassengerCount).GreaterThan(0).LessThanOrEqualTo(200);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.DriverId).NotEmpty();
    }
}
