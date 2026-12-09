using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Treneri.Commands
{
    public record KreirajTrenerCommand(KreirajTrenerDto Trener) : IRequest<TrenerDto>;

    public class KreirajTrenerHandler : IRequestHandler<KreirajTrenerCommand, TrenerDto>
    {
        private readonly IUnitOfWork _uow;

        public KreirajTrenerHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TrenerDto> Handle(KreirajTrenerCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Trener;

            if (await _uow.Treneri.EmailPostojiAsync(dto.Email))
                throw new PoslovnoPraviloException($"Email {dto.Email} je već zauzet.");

            var trener = new Trener
            {
                Ime = dto.Ime,
                Prezime = dto.Prezime,
                Email = dto.Email,
                Specijalnost = dto.Specijalnost
            };

            await _uow.Treneri.DodajAsync(trener);
            await _uow.SacuvajAsync();

            return trener.UDto();
        }
    }
}
