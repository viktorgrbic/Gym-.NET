namespace WebApi.DTOs
{
    public record KreirajClanDto(
        string Ime,
        string Prezime,
        string Email,
        DateTime DatumUclanjenja,
        string TipClanarine);
}
