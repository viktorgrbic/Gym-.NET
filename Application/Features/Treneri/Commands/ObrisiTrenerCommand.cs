using Domain.Interfaces;
using MediatR;
using Application.Exceptions;

namespace Application.Features.Treneri.Commands
{
    public record ObrisiTrenerCommand(int Id) : IRequest;

    public class ObrisiTrenerHandler : IRequestHandler<ObrisiTrenerCommand>
    {
        private readonly IUnitOfWork _uow;

        public ObrisiTrenerHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task Handle(ObrisiTrenerCommand request, CancellationToken cancellationToken)
        {
            var trener = await _uow.Treneri.VratiSaTreninzimaAsync(request.Id)
                ?? throw new NotFoundException("Trener", request.Id);

            if (trener.Treninzi.Count > 0)
                throw new PoslovnoPraviloException("Trener ima treninge i ne može se obrisati.");

            _uow.Treneri.Obrisi(trener);
            await _uow.SacuvajAsync();
        }
    }
}
