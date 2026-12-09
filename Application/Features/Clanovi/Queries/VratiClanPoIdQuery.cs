using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Clanovi.Queries
{
    public record VratiClanPoIdQuery(int Id) : IRequest<ClanDto>;



    public class VratiClanPoIdHandler : IRequestHandler<VratiClanPoIdQuery, ClanDto>
    {
        private readonly IUnitOfWork _uow;

        public VratiClanPoIdHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ClanDto> Handle(VratiClanPoIdQuery request, CancellationToken ct)
        {
            var clan = await _uow.Clanovi.VratiPoIdAsync(request.Id)
                ?? throw new NotFoundException("Član", request.Id);

            return clan.ToDto();
        }
    }
}
