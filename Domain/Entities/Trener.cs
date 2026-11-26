namespace Domain.Entities
{
    public class Trener : Osoba
    {
        public string Specijalnost { get; set; } = string.Empty;
        public List<Trening> Treninzi { get; set; } = new();
    }
}
