namespace Application.DTOs
{
    public record RegistracijaDto(string Email, string Lozinka, string Ime, string Prezime, string TipClanarine);

    public record PrijavaDto(string Email, string Lozinka);

    public record TokenDto(string Token, DateTime Istice, string Email, IList<string> Uloge);
}
