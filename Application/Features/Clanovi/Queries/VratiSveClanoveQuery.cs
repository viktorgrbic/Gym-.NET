using Domain.Interfaces;
using MediatR;
using Application.DTOs;

namespace Application.Features.Clanovi.Queries
{
    public record VratiSveClanoveQuery : IRequest<List<ClanDto>>;


    public class VratiSveClanoveHandler : IRequestHandler<VratiSveClanoveQuery, List<ClanDto>>
    {
        private readonly IUnitOfWork _uow;

        public VratiSveClanoveHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<ClanDto>> Handle(VratiSveClanoveQuery request, CancellationToken ct)
        {
            var clanovi = await _uow.Clanovi.VratiSveAsync();
            return clanovi.Select(c => c.ToDto()).ToList();
        }
    }
}
