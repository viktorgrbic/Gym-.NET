using FluentValidation;
using Application.Features.Treneri.Commands;

namespace Application.Validators
{
    public class KreirajTrenerValidator : AbstractValidator<KreirajTrenerCommand>
    {
        public KreirajTrenerValidator()
        {
            RuleFor(x => x.Trener.Ime)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MaximumLength(50).WithMessage("Ime može imati najviše 50 karaktera.");

            RuleFor(x => x.Trener.Prezime)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MaximumLength(50).WithMessage("Prezime može imati najviše 50 karaktera.");

            RuleFor(x => x.Trener.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .EmailAddress().WithMessage("Email nije ispravan.")
                .MaximumLength(100).WithMessage("Email može imati najviše 100 karaktera.");

            RuleFor(x => x.Trener.Specijalnost)
                .NotEmpty().WithMessage("Specijalnost je obavezna.")
                .MaximumLength(100).WithMessage("Specijalnost može imati najviše 100 karaktera.");
        }
    }

    public class IzmeniTrenerValidator : AbstractValidator<IzmeniTrenerCommand>
    {
        public IzmeniTrenerValidator()
        {
            RuleFor(x => x.Trener.Ime)
                .NotEmpty().WithMessage("Ime je obavezno.")
                .MaximumLength(50).WithMessage("Ime može imati najviše 50 karaktera.");

            RuleFor(x => x.Trener.Prezime)
                .NotEmpty().WithMessage("Prezime je obavezno.")
                .MaximumLength(50).WithMessage("Prezime može imati najviše 50 karaktera.");

            RuleFor(x => x.Trener.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .EmailAddress().WithMessage("Email nije ispravan.")
                .MaximumLength(100).WithMessage("Email može imati najviše 100 karaktera.");

            RuleFor(x => x.Trener.Specijalnost)
                .NotEmpty().WithMessage("Specijalnost je obavezna.")
                .MaximumLength(100).WithMessage("Specijalnost može imati najviše 100 karaktera.");
        }
    }
}
