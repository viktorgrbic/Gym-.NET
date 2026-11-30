using MediatR;
using Microsoft.AspNetCore.Identity;
using WebApi.DTOs;
using WebApi.Services;

namespace WebApi.Features.Auth.Commands
{
    public record PrijavaCommand(PrijavaDto Nalog) : IRequest<TokenDto?>;

    public class PrijavaHandler : IRequestHandler<PrijavaCommand, TokenDto?>
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly JwtTokenService _jwt;

        public PrijavaHandler(UserManager<IdentityUser> userManager, JwtTokenService jwt)
        {
            _userManager = userManager;
            _jwt = jwt;
        }

        public async Task<TokenDto?> Handle(PrijavaCommand request, CancellationToken cancellationToken)
        {
            var korisnik = await _userManager.FindByEmailAsync(request.Nalog.Email);

            if (korisnik == null || !await _userManager.CheckPasswordAsync(korisnik, request.Nalog.Lozinka))
                return null;

            var uloge = await _userManager.GetRolesAsync(korisnik);
            return _jwt.NapraviToken(korisnik, uloge);
        }
    }
}