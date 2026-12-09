using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Treneri.Commands
{
    public record IzmeniTrenerCommand(int Id, IzmeniTrenerDto Trener) : IRequest<TrenerDto>;

    public class IzmeniTrenerHandler : IRequestHandler<IzmeniTrenerCommand, TrenerDto>
    {
        private readonly IUnitOfWork _uow;

        public IzmeniTrenerHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TrenerDto> Handle(IzmeniTrenerCommand request, CancellationToken cancellationToken)
        {
            var trener = await _uow.Treneri.VratiPoIdAsync(request.Id)
                ?? throw new NotFoundException("Trener", request.Id);

            var dto = request.Trener;

            if (dto.Email != trener.Email && await _uow.Treneri.EmailPostojiAsync(dto.Email))
                throw new PoslovnoPraviloException($"Email {dto.Email} je već zauzet.");

            trener.Ime = dto.Ime;
            trener.Prezime = dto.Prezime;
            trener.Email = dto.Email;
            trener.Specijalnost = dto.Specijalnost;

            await _uow.SacuvajAsync();

            return trener.UDto();
        }
    }
}