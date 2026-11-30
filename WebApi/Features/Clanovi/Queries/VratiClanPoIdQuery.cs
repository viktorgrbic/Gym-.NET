using MediatR;
using WebApi.DTOs;

namespace WebApi.Features.Clanovi.Queries
{
    public record VratiClanPoIdQuery(int Id) : IRequest<ClanDto>;
}
