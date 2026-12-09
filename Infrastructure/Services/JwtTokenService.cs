using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Application.DTOs;
using Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class JwtTokenService:IJwtTokenService
    {
        private readonly IConfiguration _config;

        public JwtTokenService(IConfiguration config)
        {
            _config = config;
        }

        public TokenDto NapraviToken(IdentityUser korisnik, IList<string> uloge)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, korisnik.Id),
                new Claim(JwtRegisteredClaimNames.Email, korisnik.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var uloga in uloge)
                claims.Add(new Claim(ClaimTypes.Role, uloga));

            var kljuc = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Kljuc"]!));
            var potpis = new SigningCredentials(kljuc, SecurityAlgorithms.HmacSha256);
            var istice = DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:TrajanjeMinuta"]!));

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Izdavac"],
                audience: _config["Jwt:Publika"],
                claims: claims,
                expires: istice,
                signingCredentials: potpis);

            return new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), istice, korisnik.Email!, uloge);
        }
    }
}
