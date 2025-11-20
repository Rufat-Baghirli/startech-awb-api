using FluentValidation;
using StarTechTask.Application.Dtos;

namespace StarTechTask.Application.Validators
{
    public class CreateManifestDtoValidator : AbstractValidator<CreateManifestDto>
    {
        public CreateManifestDtoValidator()
        {
            RuleFor(x => x.FlightNumber).NotEmpty().MaximumLength(20);
            RuleFor(x => x.DepartureAirport).NotEmpty().MaximumLength(10);
            RuleFor(x => x.ArrivalAirport).NotEmpty().MaximumLength(10);
            RuleFor(x => x.DepartureDate).NotEmpty().LessThan(DateTime.UtcNow.AddYears(5)); // Optional: future date limit
            RuleFor(x => x.PackageIds)
                .NotEmpty().WithMessage("At least one packageId must be provided.")
                .Must(ids => ids.All(id => id > 0)).WithMessage("All packageIds must be positive integers.");
        }
    }
}
