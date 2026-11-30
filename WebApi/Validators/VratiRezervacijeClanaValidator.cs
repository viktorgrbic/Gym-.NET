using FluentValidation;
using WebApi.Features.Rezervacije.Queries;

namespace WebApi.Validators
{
    public class VratiRezervacijeClanaValidator : AbstractValidator<VratiRezervacijeClanaQuery>
    {
        public VratiRezervacijeClanaValidator()
        {
            RuleFor(x => x.ClanId).GreaterThan(0);
        }
    }
}
