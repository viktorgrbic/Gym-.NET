using MediatR;
using Application.DTOs;
using Application.Services;
using Domain.Interfaces;

namespace Application.Features.Asistent.Commands
{
    public record PitajAsistentaCommand(AsistentPitanjeDto Zahtev, string? EmailClana) : IRequest<AsistentOdgovorDto>;

    public class PitajAsistentaHandler : IRequestHandler<PitajAsistentaCommand, AsistentOdgovorDto>
    {
        private readonly AsistentService _asistent;
        private readonly IUnitOfWork _uow;

        public PitajAsistentaHandler(AsistentService asistent, IUnitOfWork uow)
        {
            _asistent = asistent;
            _uow = uow;
        }

        public async Task<AsistentOdgovorDto> Handle(PitajAsistentaCommand request, CancellationToken cancellationToken)
        {
            int? clanId = null;

            if (request.EmailClana != null)
            {
                var clan = await _uow.Clanovi.VratiPoEmailuAsync(request.EmailClana);
                clanId = clan?.Id;
            }

            return await _asistent.PitajAsync(request.Zahtev.Pitanje, request.Zahtev.KoristiAlate, clanId, cancellationToken);
        }
    }
}