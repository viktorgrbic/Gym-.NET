using MediatR;
using Microsoft.AspNetCore.Identity;
using WebApi.DTOs;
using WebApi.Exceptions;
using WebApi.Services;

namespace WebApi.Features.Auth.Commands
{
    public record RegistracijaCommand(RegistracijaDto Nalog) : IRequest<TokenDto>;

    public class RegistracijaHandler : IRequestHandler<RegistracijaCommand, TokenDto>
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly JwtTokenService _jwt;

        public RegistracijaHandler(UserManager<IdentityUser> userManager, JwtTokenService jwt)
        {
            _userManager = userManager;
            _jwt = jwt;
        }

        public async Task<TokenDto> Handle(RegistracijaCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Nalog;

            if (await _userManager.FindByEmailAsync(dto.Email) != null)
                throw new PoslovnoPraviloException("Nalog sa ovim emailom već postoji.");

            var korisnik = new IdentityUser { UserName = dto.Email, Email = dto.Email };
            var rezultat = await _userManager.CreateAsync(korisnik, dto.Lozinka);

            if (!rezultat.Succeeded)
                throw new PoslovnoPraviloException(string.Join(" ", rezultat.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(korisnik, "Clan");

            return _jwt.NapraviToken(korisnik, new List<string> { "Clan" });
        }
    }
}