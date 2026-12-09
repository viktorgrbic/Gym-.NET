using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Features.Clanovi.Commands;
using Application.Features.Clanovi.Queries;

namespace WebApi.Controllers
{
    [Authorize(Roles = "Admin,Trener")]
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

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ClanDto>> Kreiraj(KreirajClanDto dto)
        {
            var clan = await _mediator.Send(new KreirajClanCommand(dto));
            return CreatedAtAction(nameof(VratiPoId), new { id = clan.Id }, clan);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ClanDto>> Izmeni(int id, IzmeniClanDto dto) => Ok(await _mediator.Send(new IzmeniClanCommand(id, dto)));

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Obrisi(int id)
        {
            await _mediator.Send(new ObrisiClanCommand(id));
            return NoContent();
        }
    }
}
