using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Clanovi.Queries
{
    public record VratiClanPoEmailuQuery(string Email) : IRequest<ClanDto>;

    public class VratiClanPoEmailuHandler : IRequestHandler<VratiClanPoEmailuQuery, ClanDto>
    {
        private readonly IUnitOfWork _uow;

        public VratiClanPoEmailuHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ClanDto> Handle(VratiClanPoEmailuQuery request, CancellationToken cancellationToken)
        {
            var clan = await _uow.Clanovi.VratiPoEmailuAsync(request.Email)
                ?? throw new NotFoundException("Ovaj nalog nije povezan ni sa jednim članom teretane.");

            return clan.ToDto();
        }
    }
}