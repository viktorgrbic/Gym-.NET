using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Features.Treneri.Commands;
using Application.Features.Treneri.Queries;

namespace WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/treneri")]
    public class TreneriController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TreneriController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<TrenerDto>>> VratiSve()
        {
            var treneri = await _mediator.Send(new VratiSveTrenereQuery());
            return Ok(treneri);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TrenerDto>> VratiPoId(int id)
        {
            var trener = await _mediator.Send(new VratiTrenerPoIdQuery(id));
            return Ok(trener);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<TrenerDto>> Kreiraj(KreirajTrenerDto dto)
        {
            var trener = await _mediator.Send(new KreirajTrenerCommand(dto));
            return CreatedAtAction(nameof(VratiPoId), new { id = trener.Id }, trener);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<TrenerDto>> Izmeni(int id, IzmeniTrenerDto dto)
        {
            var trener = await _mediator.Send(new IzmeniTrenerCommand(id, dto));
            return Ok(trener);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Obrisi(int id)
        {
            await _mediator.Send(new ObrisiTrenerCommand(id));
            return NoContent();
        }
    }
}