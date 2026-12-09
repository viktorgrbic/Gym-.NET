using FluentValidation;
using Application.Features.Treninzi.Commands;
using Application.Features.Treninzi.Queries;

namespace Application.Validators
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

    public class PretraziTreningeValidator : AbstractValidator<PretraziTreningeQuery>
    {
        public PretraziTreningeValidator()
        {
            RuleFor(x => x.PosleSata)
                .InclusiveBetween(0, 23).WithMessage("Sat mora biti od 0 do 23.")
                .When(x => x.PosleSata.HasValue);

            RuleFor(x => x.TrenerId)
                .GreaterThan(0).WithMessage("Id trenera mora biti pozitivan.")
                .When(x => x.TrenerId.HasValue);

            RuleFor(x => x.DatumDo)
                .Must((upit, datumDo) => datumDo >= upit.DatumOd)
                .WithMessage("Datum do ne može biti pre datuma od.")
                .When(x => x.DatumOd.HasValue && x.DatumDo.HasValue);
        }
    }
}