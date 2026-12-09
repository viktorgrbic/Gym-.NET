using Domain.Entities;
using Application.DTOs;

namespace Application.Features.Rezervacije
{
    public static class RezervacijaMappings
    {
        // Trening mora biti učitan (Include) ili postavljen pre poziva
        public static RezervacijaDto ToDto(this Rezervacija r) =>
            new(r.ClanId,
                r.TreningId,
                r.Trening!.Naziv,
                r.Trening.DatumIVreme,
                r.DatumRezervacije,
                r.Status.ToString());
    }
}
