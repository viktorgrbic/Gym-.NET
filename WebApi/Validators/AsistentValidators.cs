using FluentValidation;
using WebApi.Features.Asistent.Commands;

namespace WebApi.Validators
{
    public class PitajAsistentaValidator : AbstractValidator<PitajAsistentaCommand>
    {
        public PitajAsistentaValidator()
        {
            RuleFor(x => x.Zahtev.Pitanje)
                .NotEmpty().WithMessage("Pitanje je obavezno.")
                .MaximumLength(500).WithMessage("Pitanje moze imati najvise 500 karaktera.");
        }
    }
}