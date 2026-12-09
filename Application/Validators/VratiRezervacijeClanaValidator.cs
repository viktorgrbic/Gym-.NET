using FluentValidation;
using Application.Features.Rezervacije.Queries;

namespace Application.Validators
{
    public class VratiRezervacijeClanaValidator : AbstractValidator<VratiRezervacijeClanaQuery>
    {
        public VratiRezervacijeClanaValidator()
        {
            RuleFor(x => x.ClanId).GreaterThan(0);
        }
    }
}
