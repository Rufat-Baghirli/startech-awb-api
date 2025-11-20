using FluentValidation;
using StarTechTask.Application.Dtos;

namespace StarTechTask.Application.Validators
{
    public class CreatePackageDtoValidator : AbstractValidator<CreatePackageDto>
    {
        public CreatePackageDtoValidator()
        {
            RuleFor(x => x.Weight).GreaterThan(0).WithMessage("Weight must be greater than 0.");
            RuleFor(x => x.Length).GreaterThanOrEqualTo(0).WithMessage("Length must be non-negative.");
            RuleFor(x => x.Width).GreaterThanOrEqualTo(0).WithMessage("Width must be non-negative.");
            RuleFor(x => x.Height).GreaterThanOrEqualTo(0).WithMessage("Height must be non-negative.");
            RuleFor(x => x.SenderName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.ReceiverName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.ReceiverAddress).NotEmpty().MaximumLength(1000);
        }
    }
}
