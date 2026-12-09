using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Clanovi.Commands
{
    public record IzmeniClanCommand(int Id, IzmeniClanDto Dto) : IRequest<ClanDto>;


    public class IzmeniClanHandler : IRequestHandler<IzmeniClanCommand, ClanDto>
    {
        private readonly IUnitOfWork _uow;

        public IzmeniClanHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ClanDto> Handle(IzmeniClanCommand request, CancellationToken ct)
        {
            var clan = await _uow.Clanovi.VratiPoIdAsync(request.Id) ?? throw new NotFoundException("Član", request.Id);

            var dto = request.Dto;

            if (await _uow.Clanovi.EmailPostojiAsync(dto.Email, request.Id))
                throw new PoslovnoPraviloException("Druga osoba već koristi taj email.");

            clan.Ime = dto.Ime;
            clan.Prezime = dto.Prezime;
            clan.Email = dto.Email;
            clan.TipClanarine = dto.TipClanarine;

            await _uow.SacuvajAsync();

            return clan.ToDto();
        }
    }
}
