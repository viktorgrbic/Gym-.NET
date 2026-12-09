using Application.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Application.Interfaces
{
    public interface IJwtTokenService
    {
        TokenDto NapraviToken(IdentityUser korisnik, IList<string> uloge);
    }
}