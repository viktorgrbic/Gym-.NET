using FluentValidation;
using WebApi.Features.Rezervacije.Commands;

namespace WebApi.Validators
{
    public class KreirajRezervacijaValidator : AbstractValidator<KreirajRezervacijaCommand>
    {
        public KreirajRezervacijaValidator()
        {
            RuleFor(x => x.Dto.ClanId).GreaterThan(0);
            RuleFor(x => x.Dto.TreningId).GreaterThan(0);
        }
    }
}
