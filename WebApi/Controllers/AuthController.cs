using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.DTOs;
using Application.Features.Auth.Commands;
using Application.Features.Clanovi.Queries; 

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("registracija")]
        public async Task<ActionResult<TokenDto>> Registracija(RegistracijaDto dto)
        {
            var token = await _mediator.Send(new RegistracijaCommand(dto));
            return Ok(token);
        }

        [HttpPost("prijava")]
        public async Task<ActionResult<TokenDto>> Prijava(PrijavaDto dto)
        {
            var token = await _mediator.Send(new PrijavaCommand(dto));

            if (token == null)
                return Unauthorized(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Neuspešna prijava",
                    Detail = "Pogrešan email ili lozinka."
                });

            return Ok(token);
        }

        [Authorize]
        [HttpGet("ja")]
        public IActionResult Ja()
        {
            return Ok(new
            {
                Email = User.FindFirstValue(ClaimTypes.Email),
                Uloge = User.FindAll(ClaimTypes.Role).Select(c => c.Value)
            });
        }

        [Authorize]
        [HttpGet("ja/clan")]
        public async Task<ActionResult<ClanDto>> MojClan()
        {
            var email = User.FindFirstValue(ClaimTypes.Email)!;
            var clan = await _mediator.Send(new VratiClanPoEmailuQuery(email));
            return Ok(clan);
        }
    }
}