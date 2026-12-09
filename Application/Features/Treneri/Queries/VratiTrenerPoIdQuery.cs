using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Treneri.Queries
{
    public record VratiTrenerPoIdQuery(int Id) : IRequest<TrenerDto>;

    public class VratiTrenerPoIdHandler : IRequestHandler<VratiTrenerPoIdQuery, TrenerDto>
    {
        private readonly IUnitOfWork _uow;

        public VratiTrenerPoIdHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TrenerDto> Handle(VratiTrenerPoIdQuery request, CancellationToken cancellationToken)
        {
            var trener = await _uow.Treneri.VratiPoIdAsync(request.Id)
                ?? throw new NotFoundException("Trener", request.Id);

            return trener.UDto();
        }
    }
}
