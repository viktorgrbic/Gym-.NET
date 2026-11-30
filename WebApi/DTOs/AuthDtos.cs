namespace WebApi.DTOs
{
    public record RegistracijaDto(string Email, string Lozinka);

    public record PrijavaDto(string Email, string Lozinka);

    public record TokenDto(string Token, DateTime Istice, string Email, IList<string> Uloge);
}
