using MediatR;
using WebApi.DTOs;

namespace WebApi.Features.Clanovi.Queries
{
    public record VratiSveClanoveQuery : IRequest<List<ClanDto>>;
}
