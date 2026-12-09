using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Treninzi.Commands
{
    public record IzmeniTreningCommand(int Id, IzmeniTreningDto Trening) : IRequest<TreningDto>;

    public class IzmeniTreningHandler : IRequestHandler<IzmeniTreningCommand, TreningDto>
    {
        private readonly IUnitOfWork _uow;

        public IzmeniTreningHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TreningDto> Handle(IzmeniTreningCommand request, CancellationToken cancellationToken)
        {
            var trening = await _uow.Treninzi.VratiSaRezervacijamaAsync(request.Id)
                ?? throw new NotFoundException("Trening", request.Id);

            var dto = request.Trening;

            var trener = await _uow.Treneri.VratiSaTreninzimaAsync(dto.TrenerId)
                ?? throw new NotFoundException("Trener", dto.TrenerId);

            var kraj = dto.DatumIVreme.AddMinutes(dto.TrajanjeMin);

            bool trenerZauzet = trener.Treninzi.Any(t =>
                t.Id != request.Id &&
                t.DatumIVreme < kraj &&
                dto.DatumIVreme < t.DatumIVreme.AddMinutes(t.TrajanjeMin));

            if (trenerZauzet)
                throw new PoslovnoPraviloException("Trener u tom terminu već ima trening.");

            int aktivne = trening.Rezervacije.Count(r => r.Status == StatusRezervacije.Aktivna);

            if (dto.Kapacitet < aktivne)
                throw new PoslovnoPraviloException(
                    $"Kapacitet ne može biti manji od broja aktivnih rezervacija ({aktivne}).");

            trening.Naziv = dto.Naziv;
            trening.DatumIVreme = dto.DatumIVreme;
            trening.TrajanjeMin = dto.TrajanjeMin;
            trening.Kapacitet = dto.Kapacitet;
            trening.TrenerId = dto.TrenerId;

            await _uow.SacuvajAsync();

            return trening.UDto();
        }
    }
}