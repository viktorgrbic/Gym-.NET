using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Features.Treninzi.Commands;
using Application.Features.Treninzi.Queries;

namespace WebApi.Controllers    
{
    [Authorize]
    [ApiController]
    [Route("api/treninzi")]
    public class TreninziController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TreninziController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<TreningDto>>> VratiSve()
        {
            var treninzi = await _mediator.Send(new VratiSveTreningeQuery());
            return Ok(treninzi);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TreningDto>> VratiPoId(int id)
        {
            var trening = await _mediator.Send(new VratiTreningPoIdQuery(id));
            return Ok(trening);
        }

        [HttpGet("pretraga")]
        public async Task<ActionResult<List<TreningPretragaDto>>> Pretrazi(
            [FromQuery] string? naziv,
            [FromQuery] int? trenerId,
            [FromQuery] DateTime? datumOd,
            [FromQuery] DateTime? datumDo,
            [FromQuery] int? posleSata,
            [FromQuery] bool samoSlobodni = false)
        {
            var rezultat = await _mediator.Send(new PretraziTreningeQuery(
                naziv, trenerId, datumOd, datumDo, posleSata, samoSlobodni));
            return Ok(rezultat);
        }

        [Authorize(Roles = "Admin,Trener")]
        [HttpPost]
        public async Task<ActionResult<TreningDto>> Kreiraj(KreirajTreningDto dto)
        {
            var trening = await _mediator.Send(new KreirajTreningCommand(dto));
            return CreatedAtAction(nameof(VratiPoId), new { id = trening.Id }, trening);
        }

        [Authorize(Roles = "Admin,Trener")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<TreningDto>> Izmeni(int id, IzmeniTreningDto dto)
        {
            var trening = await _mediator.Send(new IzmeniTreningCommand(id, dto));
            return Ok(trening);
        }

        [Authorize(Roles = "Admin,Trener")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Obrisi(int id)
        {
            await _mediator.Send(new ObrisiTreningCommand(id));
            return NoContent();
        }
    }
}
