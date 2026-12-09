using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Rezervacije.Commands
{
    public record KreirajRezervacijaCommand(KreirajRezervacijaDto Dto) : IRequest<RezervacijaDto>;


    public class KreirajRezervacijaHandler : IRequestHandler<KreirajRezervacijaCommand, RezervacijaDto>
    {
        private readonly IUnitOfWork _uow;

        public KreirajRezervacijaHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RezervacijaDto> Handle(KreirajRezervacijaCommand request, CancellationToken ct)
        {
            var dto = request.Dto;

            // Pravilo 1: član i trening moraju postojati (404)
            if (await _uow.Clanovi.VratiPoIdAsync(dto.ClanId) == null)
                throw new NotFoundException("Član", dto.ClanId);

            var trening = await _uow.Treninzi.VratiPoIdAsync(dto.TreningId)
                ?? throw new NotFoundException("Trening", dto.TreningId);

            // Pravilo 2: trening ne sme da je počeo ili prošao (400)
            if (trening.DatumIVreme <= DateTime.Now)
                throw new PoslovnoPraviloException("Trening je već počeo ili je prošao.");

            // Pravilo 3: isti član ne može dvaput aktivno rezervisati isti trening (400)
            var postojeca = await _uow.Rezervacije.VratiAsync(dto.ClanId, dto.TreningId);
            if (postojeca is { Status: StatusRezervacije.Aktivna })
                throw new PoslovnoPraviloException("Član već ima aktivnu rezervaciju za taj trening.");

            // Pravilo 4: broj aktivnih rezervacija ne sme preći kapacitet (400)
            var brojAktivnih = await _uow.Rezervacije.BrojAktivnihAsync(dto.TreningId);
            if (brojAktivnih >= trening.Kapacitet)
                throw new PoslovnoPraviloException("Trening je popunjen.");

            Rezervacija rezervacija;

            if (postojeca != null)
            {
                // Složeni ključ dozvoljava samo jedan red po paru, pa se otkazana rezervacija vraća na Aktivna
                postojeca.Status = StatusRezervacije.Aktivna;
                postojeca.DatumRezervacije = DateTime.Now;
                rezervacija = postojeca;
            }
            else
            {
                rezervacija = new Rezervacija
                {
                    ClanId = dto.ClanId,
                    TreningId = dto.TreningId,
                    DatumRezervacije = DateTime.Now,
                    Status = StatusRezervacije.Aktivna,
                    Trening = trening
                };
                await _uow.Rezervacije.DodajAsync(rezervacija);
            }

            await _uow.SacuvajAsync();

            return rezervacija.ToDto();
        }
    }
}
