using MediatR;
using WebApi.DTOs;

namespace WebApi.Features.Clanovi.Commands
{
    public record IzmeniClanCommand(int Id, IzmeniClanDto Dto) : IRequest<ClanDto>;
}
