using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApi.Features.Test;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TestController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string ime)
            => Ok(await _mediator.Send(new PingCommand(ime ?? "")));
    }
}