using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Rezervacije.Queries
{
    public record VratiRezervacijeClanaQuery(int ClanId) : IRequest<List<RezervacijaDto>>;

    public class VratiRezervacijeClanaHandler : IRequestHandler<VratiRezervacijeClanaQuery, List<RezervacijaDto>>
    {
        private readonly IUnitOfWork _uow;

        public VratiRezervacijeClanaHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<RezervacijaDto>> Handle(VratiRezervacijeClanaQuery request, CancellationToken ct)
        {
            if (await _uow.Clanovi.VratiPoIdAsync(request.ClanId) == null)
                throw new NotFoundException("Član", request.ClanId);

            var rezervacije = await _uow.Rezervacije.VratiZaClanaAsync(request.ClanId);
            return rezervacije.Select(r => r.ToDto()).ToList();
        }
    }
}
