using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Rezervacije.Commands
{
    public record OtkaziRezervacijuCommand(int ClanId, int TreningId) : IRequest<RezervacijaDto>;


    public class OtkaziRezervacijuHandler : IRequestHandler<OtkaziRezervacijuCommand, RezervacijaDto>
    {
        private readonly IUnitOfWork _uow;

        public OtkaziRezervacijuHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RezervacijaDto> Handle(OtkaziRezervacijuCommand request, CancellationToken ct)
        {
            var rezervacija = await _uow.Rezervacije.VratiAsync(request.ClanId, request.TreningId)
                ?? throw new NotFoundException($"Rezervacija člana {request.ClanId} za trening {request.TreningId} ne postoji.");

            if (rezervacija.Status == StatusRezervacije.Otkazana)
                throw new PoslovnoPraviloException("Rezervacija je već otkazana.");

            // Otkazati se može samo pre početka treninga
            if (rezervacija.Trening!.DatumIVreme <= DateTime.Now)
                throw new PoslovnoPraviloException("Trening je već počeo ili je prošao, rezervacija se ne može otkazati.");

            // Red se ne briše, samo se menja status
            rezervacija.Status = StatusRezervacije.Otkazana;
            await _uow.SacuvajAsync();

            return rezervacija.ToDto();
        }
    }
}
