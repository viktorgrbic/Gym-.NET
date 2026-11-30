using Domain.Entities;
using WebApi.DTOs;

namespace WebApi.Features.Clanovi
{
    public static class ClanMappings
    {
        public static ClanDto ToDto(this Clan c) => new(c.Id, c.Ime, c.Prezime, c.Email, c.DatumUclanjenja, c.TipClanarine);
    }
}
