namespace WebApi.DTOs
{
    public record RezervacijaDto(
        int ClanId,
        int TreningId,
        string NazivTreninga,
        DateTime DatumIVremeTreninga,
        DateTime DatumRezervacije,
        string Status);
}
