using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Clan : Osoba
    {
        public DateTime DatumUclanjenja { get; set; }
        public string TipClanarine { get; set; } = string.Empty;
        public List<Rezervacija> Rezervacije { get; set; } = new();
    }
}
