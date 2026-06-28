using FluentValidation;

namespace CorpTransportAPI.Application.Features.Vehicles.Commands.CreateVehicle;

public class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
{
    public CreateVehicleCommandValidator()
    {
        RuleFor(x => x.RegistrationNumber)
            .NotEmpty().WithMessage("Registration number is required.")
            .MaximumLength(20);

        RuleFor(x => x.Make)
            .NotEmpty().WithMessage("Make is required.")
            .MaximumLength(50);

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model is required.")
            .MaximumLength(50);

        RuleFor(x => x.Year)
            .InclusiveBetween(2000, DateTime.UtcNow.Year + 1)
            .WithMessage("Year must be between 2000 and next year.");

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0.")
            .LessThanOrEqualTo(100);

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid vehicle type.");
    }
}
