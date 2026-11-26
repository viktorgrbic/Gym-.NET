using FluentValidation;
using MediatR;
using WebApi.Exceptions;

namespace WebApi.Features.Test
{
    public record PingCommand(string Ime) : IRequest<string>;

    public class PingValidator : AbstractValidator<PingCommand>
    {
        public PingValidator()
        {
            RuleFor(x => x.Ime).NotEmpty().WithMessage("Ime je obavezno.");
        }
    }

    public class PingHandler : IRequestHandler<PingCommand, string>
    {
        public Task<string> Handle(PingCommand request, CancellationToken ct)
        {
            if (request.Ime == "404") throw new NotFoundException("Test", 404);
            if (request.Ime == "pravilo") throw new PoslovnoPraviloException("Test pravilo.");
            if (request.Ime == "bum") throw new Exception("bum");
            return Task.FromResult($"Zdravo, {request.Ime}!");
        }
    }
}