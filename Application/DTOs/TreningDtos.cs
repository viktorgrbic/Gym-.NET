using Domain.Entities;

namespace Application.DTOs
{
    public record TreningDto(int Id, string Naziv, DateTime DatumIVreme, int TrajanjeMin, int Kapacitet, int TrenerId);

    public record KreirajTreningDto(string Naziv, DateTime DatumIVreme, int TrajanjeMin, int Kapacitet, int TrenerId);

    public record IzmeniTreningDto(string Naziv, DateTime DatumIVreme, int TrajanjeMin, int Kapacitet, int TrenerId);

    // Rezultat pretrage: ima i slobodna mesta i ime trenera
    public record TreningPretragaDto(int Id, string Naziv, DateTime DatumIVreme, int TrajanjeMin,
        int Kapacitet, int SlobodnaMesta, int TrenerId, string Trener);

    public static class TreningMapiranje
    {
        public static TreningDto UDto(this Trening t) =>
            new TreningDto(t.Id, t.Naziv, t.DatumIVreme, t.TrajanjeMin, t.Kapacitet, t.TrenerId);

        public static TreningPretragaDto UPretragaDto(this Trening t) =>
            new TreningPretragaDto(
                t.Id,
                t.Naziv,
                t.DatumIVreme,
                t.TrajanjeMin,
                t.Kapacitet,
                t.Kapacitet - t.Rezervacije.Count(r => r.Status == StatusRezervacije.Aktivna),
                t.TrenerId,
                $"{t.Trener?.Ime} {t.Trener?.Prezime}");
    }
}