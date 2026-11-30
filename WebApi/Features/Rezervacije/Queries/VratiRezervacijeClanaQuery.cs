using MediatR;
using WebApi.DTOs;

namespace WebApi.Features.Rezervacije.Queries
{
    public record VratiRezervacijeClanaQuery(int ClanId) : IRequest<List<RezervacijaDto>>;
}
