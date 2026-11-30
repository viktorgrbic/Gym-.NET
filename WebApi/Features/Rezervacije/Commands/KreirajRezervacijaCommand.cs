using MediatR;
using WebApi.DTOs;

namespace WebApi.Features.Rezervacije.Commands
{
    public record KreirajRezervacijaCommand(KreirajRezervacijaDto Dto) : IRequest<RezervacijaDto>;
}
