using MediatR;
using WebApi.DTOs;

namespace WebApi.Features.Clanovi.Commands
{
    public record KreirajClanCommand(KreirajClanDto Dto) : IRequest<ClanDto>;
}
