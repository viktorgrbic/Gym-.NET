using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Features.Asistent.Commands;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/asistent")]
    [Authorize]
    public class AsistentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AsistentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<AsistentOdgovorDto>> Pitaj(AsistentPitanjeDto dto, CancellationToken cancellationToken)
        {
            var odgovor = await _mediator.Send(new PitajAsistentaCommand(dto), cancellationToken);
            return Ok(odgovor);
        }
    }
}
