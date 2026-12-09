using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Features.Rezervacije.Commands;
using Application.Features.Rezervacije.Queries;

namespace WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/rezervacije")]
    public class RezervacijeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RezervacijeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin,Clan")]
        [HttpPost]
        public async Task<ActionResult<RezervacijaDto>> Kreiraj(KreirajRezervacijaDto dto)
        {
            var rezervacija = await _mediator.Send(new KreirajRezervacijaCommand(dto));
            return CreatedAtAction(nameof(VratiRezervacijeClana), new { clanId = rezervacija.ClanId }, rezervacija);
        }

        [HttpGet("clan/{clanId:int}")]
        public async Task<ActionResult<List<RezervacijaDto>>> VratiRezervacijeClana(int clanId)
            => Ok(await _mediator.Send(new VratiRezervacijeClanaQuery(clanId)));

        [Authorize(Roles = "Admin,Clan")]
        [HttpPut("{clanId:int}/{treningId:int}/otkazi")]
        public async Task<ActionResult<RezervacijaDto>> Otkazi(int clanId, int treningId)
            => Ok(await _mediator.Send(new OtkaziRezervacijuCommand(clanId, treningId)));
    }
}
