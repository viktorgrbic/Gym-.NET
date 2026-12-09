namespace Application.DTOs
{
    public record ClanDto(
        int Id,
        string Ime,
        string Prezime,
        string Email,
        DateTime DatumUclanjenja,
        string TipClanarine);
}
