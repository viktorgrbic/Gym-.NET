using Domain.Interfaces;
using MediatR;
using Application.DTOs;
namespace Application.Features.Treninzi.Queries
{
    public record VratiSveTreningeQuery() : IRequest<List<TreningDto>>;

    public class VratiSveTreningeHandler : IRequestHandler<VratiSveTreningeQuery, List<TreningDto>>
    {
        private readonly IUnitOfWork _uow;

        public VratiSveTreningeHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<TreningDto>> Handle(VratiSveTreningeQuery request, CancellationToken cancellationToken)
        {
            var treninzi = await _uow.Treninzi.VratiSveAsync();
            return treninzi.Select(t => t.UDto()).ToList();
        }
    }
}