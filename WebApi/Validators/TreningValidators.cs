using FluentValidation;
using WebApi.Features.Treninzi.Commands;

namespace WebApi.Validators
{
    public class KreirajTreningValidator : AbstractValidator<KreirajTreningCommand>
    {
        public KreirajTreningValidator()
        {
            RuleFor(x => x.Trening.Naziv)
                .NotEmpty().WithMessage("Naziv je obavezan.")
                .MaximumLength(100).WithMessage("Naziv može imati najviše 100 karaktera.");

            RuleFor(x => x.Trening.DatumIVreme)
                .Must(d => d > DateTime.Now).WithMessage("Trening mora biti u budućnosti.");

            RuleFor(x => x.Trening.TrajanjeMin)
                .InclusiveBetween(15, 180).WithMessage("Trajanje mora biti od 15 do 180 minuta.");

            RuleFor(x => x.Trening.Kapacitet)
                .InclusiveBetween(1, 50).WithMessage("Kapacitet mora biti od 1 do 50.");

            RuleFor(x => x.Trening.TrenerId)
                .GreaterThan(0).WithMessage("Trener je obavezan.");
        }
    }

    public class IzmeniTreningValidator : AbstractValidator<IzmeniTreningCommand>
    {
        public IzmeniTreningValidator()
        {
            RuleFor(x => x.Trening.Naziv)
                .NotEmpty().WithMessage("Naziv je obavezan.")
                .MaximumLength(100).WithMessage("Naziv može imati najviše 100 karaktera.");

            RuleFor(x => x.Trening.DatumIVreme)
                .Must(d => d > DateTime.Now).WithMessage("Trening mora biti u budućnosti.");

            RuleFor(x => x.Trening.TrajanjeMin)
                .InclusiveBetween(15, 180).WithMessage("Trajanje mora biti od 15 do 180 minuta.");

            RuleFor(x => x.Trening.Kapacitet)
                .InclusiveBetween(1, 50).WithMessage("Kapacitet mora biti od 1 do 50.");

            RuleFor(x => x.Trening.TrenerId)
                .GreaterThan(0).WithMessage("Trener je obavezan.");
        }
    }
}