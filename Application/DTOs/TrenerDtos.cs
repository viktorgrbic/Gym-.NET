using Domain.Entities;

namespace Application.DTOs
{
    // Izlaz: ono što API vraća klijentu
    public record TrenerDto(int Id, string Ime, string Prezime, string Email, string Specijalnost);

    // Ulaz za POST (nema Id, njega dodeljuje baza)
    public record KreirajTrenerDto(string Ime, string Prezime, string Email, string Specijalnost);

    // Ulaz za PUT (Id dolazi iz rute, ne iz tela zahteva)
    public record IzmeniTrenerDto(string Ime, string Prezime, string Email, string Specijalnost);

    public static class TrenerMapiranje
    {
        // Pretvara entitet u DTO; poziva se kao trener.UDto()
        public static TrenerDto UDto(this Trener t) =>
            new TrenerDto(t.Id, t.Ime, t.Prezime, t.Email, t.Specijalnost);
    }
}