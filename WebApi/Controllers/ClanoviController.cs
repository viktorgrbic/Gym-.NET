using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Features.Clanovi.Commands;
using WebApi.Features.Clanovi.Queries;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/clanovi")]
    public class ClanoviController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ClanoviController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClanDto>>> VratiSve() => Ok(await _mediator.Send(new VratiSveClanoveQuery()));

        [HttpGet("{id}")]
        public async Task<ActionResult<ClanDto>> VratiPoId(int id) => Ok(await _mediator.Send(new VratiClanPoIdQuery(id)));

        [HttpPost]
        public async Task<ActionResult<ClanDto>> Kreiraj(KreirajClanDto dto)
        {
            var clan = await _mediator.Send(new KreirajClanCommand(dto));
            return CreatedAtAction(nameof(VratiPoId), new { id = clan.Id }, clan);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ClanDto>> Izmeni(int id, IzmeniClanDto dto) => Ok(await _mediator.Send(new IzmeniClanCommand(id, dto)));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Obrisi(int id)
        {
            await _mediator.Send(new ObrisiClanCommand(id));
            return NoContent();
        }
    }
}
