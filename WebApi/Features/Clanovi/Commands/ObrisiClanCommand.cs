using MediatR;

namespace WebApi.Features.Clanovi.Commands
{
    public record ObrisiClanCommand(int Id) : IRequest;
}
