using FluentValidation;
using Application.Features.Clanovi.Commands;

namespace Application.Validators
{
    public class KreirajClanValidator : AbstractValidator<KreirajClanCommand>
    {
        public static readonly string[] DozvoljeniTipovi = { "Osnovna", "Premium", "Studentska" };

        public KreirajClanValidator()
        {
            RuleFor(x => x.Dto.Ime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Dto.Prezime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Dto.Email).NotEmpty().EmailAddress().MaximumLength(100);
            RuleFor(x => x.Dto.DatumUclanjenja)
                .LessThanOrEqualTo(_ => DateTime.Today)
                .WithMessage("Datum učlanjenja ne može biti u budućnosti.");
            RuleFor(x => x.Dto.TipClanarine)
                .NotEmpty()
                .Must(t => DozvoljeniTipovi.Contains(t))
                .WithMessage("Tip članarine mora biti: Osnovna, Premium ili Studentska.");
        }
    }
}
