using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Clanovi.Commands
{
    public record KreirajClanCommand(KreirajClanDto Dto) : IRequest<ClanDto>;

    public class KreirajClanHandler : IRequestHandler<KreirajClanCommand, ClanDto>
    {
        private readonly IUnitOfWork _uow;

        public KreirajClanHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ClanDto> Handle(KreirajClanCommand request, CancellationToken ct)
        {
            var dto = request.Dto;

            if (await _uow.Clanovi.EmailPostojiAsync(dto.Email))
                throw new PoslovnoPraviloException("Osoba sa tim email-om već postoji.");

            var clan = new Clan
            {
                Ime = dto.Ime,
                Prezime = dto.Prezime,
                Email = dto.Email,
                DatumUclanjenja = dto.DatumUclanjenja,
                TipClanarine = dto.TipClanarine
            };

            await _uow.Clanovi.DodajAsync(clan);
            await _uow.SacuvajAsync();

            return clan.ToDto();
        }
    }
}
