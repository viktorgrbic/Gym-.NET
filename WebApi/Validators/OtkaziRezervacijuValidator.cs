using FluentValidation;
using WebApi.Features.Rezervacije.Commands;

namespace WebApi.Validators
{
    public class OtkaziRezervacijuValidator : AbstractValidator<OtkaziRezervacijuCommand>
    {
        public OtkaziRezervacijuValidator()
        {
            RuleFor(x => x.ClanId).GreaterThan(0);
            RuleFor(x => x.TreningId).GreaterThan(0);
        }
    }
}
