using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Treninzi.Commands
{
    public record KreirajTreningCommand(KreirajTreningDto Trening) : IRequest<TreningDto>;

    public class KreirajTreningHandler : IRequestHandler<KreirajTreningCommand, TreningDto>
    {
        private readonly IUnitOfWork _uow;

        public KreirajTreningHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TreningDto> Handle(KreirajTreningCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Trening;

            var trener = await _uow.Treneri.VratiSaTreninzimaAsync(dto.TrenerId)
                ?? throw new NotFoundException("Trener", dto.TrenerId);

            var kraj = dto.DatumIVreme.AddMinutes(dto.TrajanjeMin);

            bool trenerZauzet = trener.Treninzi.Any(t =>
                t.DatumIVreme < kraj &&
                dto.DatumIVreme < t.DatumIVreme.AddMinutes(t.TrajanjeMin));

            if (trenerZauzet)
                throw new PoslovnoPraviloException("Trener u tom terminu već ima trening.");

            var trening = new Trening
            {
                Naziv = dto.Naziv,
                DatumIVreme = dto.DatumIVreme,
                TrajanjeMin = dto.TrajanjeMin,
                Kapacitet = dto.Kapacitet,
                TrenerId = dto.TrenerId
            };

            await _uow.Treninzi.DodajAsync(trening);
            await _uow.SacuvajAsync();

            return trening.UDto();
        }
    }
}