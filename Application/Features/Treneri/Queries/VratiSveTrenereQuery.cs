using Domain.Interfaces;
using MediatR;
using Application.DTOs;

namespace Application.Features.Treneri.Queries
{
    public record VratiSveTrenereQuery() : IRequest<List<TrenerDto>>;

    public class VratiSveTrenereHandler : IRequestHandler<VratiSveTrenereQuery, List<TrenerDto>>
    {
        private readonly IUnitOfWork _uow;

        public VratiSveTrenereHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<TrenerDto>> Handle(VratiSveTrenereQuery request, CancellationToken cancellationToken)
        {
            var treneri = await _uow.Treneri.VratiSveAsync();
            return treneri.Select(t => t.UDto()).ToList();
        }
    }
}
