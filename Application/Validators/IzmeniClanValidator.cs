using FluentValidation;
using Application.Features.Clanovi.Commands;

namespace Application.Validators
{
    public class IzmeniClanValidator : AbstractValidator<IzmeniClanCommand>
    {
        public IzmeniClanValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.Dto.Ime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Dto.Prezime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Dto.Email).NotEmpty().EmailAddress().MaximumLength(100);
            RuleFor(x => x.Dto.TipClanarine)
                .NotEmpty()
                .Must(t => KreirajClanValidator.DozvoljeniTipovi.Contains(t))
                .WithMessage("Tip članarine mora biti: Osnovna, Premium ili Studentska.");
        }
    }
}
