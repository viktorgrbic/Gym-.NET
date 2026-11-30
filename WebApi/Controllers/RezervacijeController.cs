using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Features.Rezervacije.Commands;
using WebApi.Features.Rezervacije.Queries;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/rezervacije")]
    public class RezervacijeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RezervacijeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<RezervacijaDto>> Kreiraj(KreirajRezervacijaDto dto)
        {
            var rezervacija = await _mediator.Send(new KreirajRezervacijaCommand(dto));
            return CreatedAtAction(nameof(VratiRezervacijeClana), new { clanId = rezervacija.ClanId }, rezervacija);
        }

        [HttpGet("clan/{clanId:int}")]
        public async Task<ActionResult<List<RezervacijaDto>>> VratiRezervacijeClana(int clanId)
            => Ok(await _mediator.Send(new VratiRezervacijeClanaQuery(clanId)));

        [HttpPut("{clanId:int}/{treningId:int}/otkazi")]
        public async Task<ActionResult<RezervacijaDto>> Otkazi(int clanId, int treningId)
            => Ok(await _mediator.Send(new OtkaziRezervacijuCommand(clanId, treningId)));
    }
}
