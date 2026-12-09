using FluentValidation;
using Application.Features.Asistent.Commands;

namespace Application.Validators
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