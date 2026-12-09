namespace Application.DTOs
{
    // Ulaz: pitanje i prekidac "sa alatima / bez alata" (za merenje)
    public record AsistentPitanjeDto(string Pitanje, bool KoristiAlate);

    // Jedan poziv alata: koji alat i sa kojim parametrima
    public record PozivAlataDto(string Alat, string Parametri);

    // Izlaz: odgovor modela, svi pozivi alata i koliko je trajalo
    public record AsistentOdgovorDto(string Odgovor, List<PozivAlataDto> PozvaniAlati, long TrajanjeMs);
}
