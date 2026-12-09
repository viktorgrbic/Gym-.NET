using Domain.Interfaces;
using MediatR;
using Application.Exceptions;

namespace Application.Features.Clanovi.Commands
{
    public record ObrisiClanCommand(int Id) : IRequest;


    public class ObrisiClanHandler : IRequestHandler<ObrisiClanCommand>
    {
        private readonly IUnitOfWork _uow;

        public ObrisiClanHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(ObrisiClanCommand request, CancellationToken ct)
        {
            var clan = await _uow.Clanovi.VratiSaRezervacijamaAsync(request.Id)
                ?? throw new NotFoundException("Član", request.Id);

            // FK ka Rezervaciji je Restrict, a istorija rezervacija mora da ostane
            if (clan.Rezervacije.Count > 0)
                throw new PoslovnoPraviloException("Član ima rezervacije i ne može se obrisati.");

            _uow.Clanovi.Obrisi(clan);
            await _uow.SacuvajAsync();
        }
    }
}
