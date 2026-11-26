namespace Domain.Entities
{
    public class Trening
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public DateTime DatumIVreme { get; set; }
        public int TrajanjeMin { get; set; }
        public int Kapacitet { get; set; }

        public int TrenerId { get; set; }
        public Trener? Trener { get; set; }

        public List<Rezervacija> Rezervacije { get; set; } = new();
    }
}