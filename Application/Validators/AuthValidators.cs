using FluentValidation;
using Application.Features.Auth.Commands;

namespace Application.Validators
{
    public class RegistracijaValidator : AbstractValidator<RegistracijaCommand>
    {
        public RegistracijaValidator()
        {
            RuleFor(x => x.Nalog.Email)
                .NotEmpty().WithMessage("Email je obavezan.")
                .EmailAddress().WithMessage("Email nije ispravan.");

            RuleFor(x => x.Nalog.Lozinka)
                .NotEmpty().WithMessage("Lozinka je obavezna.")
                .MinimumLength(6).WithMessage("Lozinka mora imati najmanje 6 karaktera.")
                .Matches("[0-9]").WithMessage("Lozinka mora sadržati bar jednu cifru.");


            RuleFor(x => x.Nalog.Ime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Nalog.Prezime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Nalog.TipClanarine)
                .Must(t => KreirajClanValidator.DozvoljeniTipovi.Contains(t))
                .WithMessage("Tip članarine mora biti: Osnovna, Premium ili Studentska.");
        }
    }

    public class PrijavaValidator : AbstractValidator<PrijavaCommand>
    {
        public PrijavaValidator()
        {
            RuleFor(x => x.Nalog.Email).NotEmpty().WithMessage("Email je obavezan.");
            RuleFor(x => x.Nalog.Lozinka).NotEmpty().WithMessage("Lozinka je obavezna.");
        }
    }
}
