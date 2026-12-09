using Domain.Interfaces;
using MediatR;
using Application.Exceptions;

namespace Application.Features.Treninzi.Commands
{
    public record ObrisiTreningCommand(int Id) : IRequest;

    public class ObrisiTreningHandler : IRequestHandler<ObrisiTreningCommand>
    {
        private readonly IUnitOfWork _uow;

        public ObrisiTreningHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(ObrisiTreningCommand request, CancellationToken cancellationToken)
        {
            var trening = await _uow.Treninzi.VratiSaRezervacijamaAsync(request.Id)
                ?? throw new NotFoundException("Trening", request.Id);

            if (trening.Rezervacije.Count > 0)
                throw new PoslovnoPraviloException("Trening ima rezervacije i ne može se obrisati.");

            _uow.Treninzi.Obrisi(trening);
            await _uow.SacuvajAsync();
        }
    }
}