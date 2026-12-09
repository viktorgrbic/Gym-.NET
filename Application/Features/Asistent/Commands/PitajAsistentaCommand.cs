using MediatR;
using Application.DTOs;
using Application.Services;

namespace Application.Features.Asistent.Commands
{
    public record PitajAsistentaCommand(AsistentPitanjeDto Zahtev) : IRequest<AsistentOdgovorDto>;

    public class PitajAsistentaHandler : IRequestHandler<PitajAsistentaCommand, AsistentOdgovorDto>
    {
        private readonly AsistentService _asistent;

        public PitajAsistentaHandler(AsistentService asistent)
        {
            _asistent = asistent;
        }

        public async Task<AsistentOdgovorDto> Handle(PitajAsistentaCommand request, CancellationToken cancellationToken)
        {
            return await _asistent.PitajAsync(request.Zahtev.Pitanje, request.Zahtev.KoristiAlate, cancellationToken);
        }
    }
}