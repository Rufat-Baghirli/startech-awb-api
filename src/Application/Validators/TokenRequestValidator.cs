using FluentValidation;
using StarTechTask.Application.Dtos;

namespace StarTechTask.Application.Validators
{
    public class TokenRequestValidator : AbstractValidator<TokenRequest>
    {
        public TokenRequestValidator()
        {
            RuleFor(x => x.ClientId)
                .NotEmpty().WithMessage("ClientId boş ola bilməz.");

            RuleFor(x => x.ClientSecret)
                .NotEmpty().WithMessage("ClientSecret boş ola bilməz.");
        }
    }
}
