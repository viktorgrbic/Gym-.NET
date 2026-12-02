using MediatR;
using Microsoft.AspNetCore.Identity;
using WebApi.DTOs;
using WebApi.Exceptions;
using WebApi.Services;
using Domain.Entities;
using Domain.Interfaces;

namespace WebApi.Features.Auth.Commands
{
    public record RegistracijaCommand(RegistracijaDto Nalog) : IRequest<TokenDto>;

    public class RegistracijaHandler : IRequestHandler<RegistracijaCommand, TokenDto>
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly JwtTokenService _jwt;
        private readonly IUnitOfWork _uow;

        public RegistracijaHandler(UserManager<IdentityUser> userManager, JwtTokenService jwt, IUnitOfWork uow)
        {
            _userManager = userManager;
            _jwt = jwt;
            _uow = uow;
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


            // Nalog clana mora imati i zapis u tabeli Clanovi (za rezervacije).
            // Ako je admin vec uneo clana sa ovim emailom, samo se povezuju preko emaila.
            if (await _uow.Clanovi.VratiPoEmailuAsync(dto.Email) == null)
            {
                var clan = new Clan
                {
                    Ime = dto.Ime,
                    Prezime = dto.Prezime,
                    Email = dto.Email,
                    DatumUclanjenja = DateTime.Today,
                    TipClanarine = dto.TipClanarine
                };

                await _uow.Clanovi.DodajAsync(clan);
                await _uow.SacuvajAsync();
            }

            return _jwt.NapraviToken(korisnik, new List<string> { "Clan" });
        }
    }
}