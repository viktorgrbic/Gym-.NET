using MediatR;
using WebApi.DTOs;

namespace WebApi.Features.Rezervacije.Commands
{
    public record OtkaziRezervacijuCommand(int ClanId, int TreningId) : IRequest<RezervacijaDto>;
}
