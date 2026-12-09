using Domain.Interfaces;
using MediatR;
using Application.DTOs;
using Application.Exceptions;

namespace Application.Features.Treninzi.Queries
{
    public record VratiTreningPoIdQuery(int Id) : IRequest<TreningDto>;

    public class VratiTreningPoIdHandler : IRequestHandler<VratiTreningPoIdQuery, TreningDto>
    {
        private readonly IUnitOfWork _uow;

        public VratiTreningPoIdHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<TreningDto> Handle(VratiTreningPoIdQuery request, CancellationToken cancellationToken)
        {
            var trening = await _uow.Treninzi.VratiPoIdAsync(request.Id)
                ?? throw new NotFoundException("Trening", request.Id);

            return trening.UDto();
        }
    }
}