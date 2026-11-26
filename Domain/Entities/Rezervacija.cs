using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Rezervacija
    {
        public int ClanId { get; set; }
        public Clan? Clan { get; set; }

        public int TreningId { get; set; }
        public Trening? Trening { get; set; }

        public DateTime DatumRezervacije { get; set; }
        public StatusRezervacije Status { get; set; } = StatusRezervacije.Aktivna;
    }
}
