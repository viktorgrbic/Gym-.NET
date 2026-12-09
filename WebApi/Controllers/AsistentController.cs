using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.Features.Asistent.Commands;
using System.Security.Claims;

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
            // Ko pita saznajemo iz tokena, nikad iz teksta pitanja
            var emailClana = User.IsInRole("Clan") ? User.FindFirstValue(ClaimTypes.Email) : null;

            var odgovor = await _mediator.Send(new PitajAsistentaCommand(dto, emailClana), cancellationToken);
            return Ok(odgovor);
        }
    }
}
