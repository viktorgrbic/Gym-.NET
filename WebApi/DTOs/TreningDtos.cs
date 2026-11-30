using Domain.Entities;

namespace WebApi.DTOs
{
    public record TreningDto(int Id, string Naziv, DateTime DatumIVreme, int TrajanjeMin, int Kapacitet, int TrenerId);

    public record KreirajTreningDto(string Naziv, DateTime DatumIVreme, int TrajanjeMin, int Kapacitet, int TrenerId);

    public record IzmeniTreningDto(string Naziv, DateTime DatumIVreme, int TrajanjeMin, int Kapacitet, int TrenerId);

    public static class TreningMapiranje
    {
        public static TreningDto UDto(this Trening t) =>
            new TreningDto(t.Id, t.Naziv, t.DatumIVreme, t.TrajanjeMin, t.Kapacitet, t.TrenerId);
    }
}