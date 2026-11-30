using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TreningRepository : Repository<Trening>, ITreningRepository
    {
        public TreningRepository(TeretanaContext context) : base(context) { }

        public async Task<Trening?> VratiSaRezervacijamaAsync(int id) =>
            await _dbSet.Include(t => t.Rezervacije).FirstOrDefaultAsync(t => t.Id == id);

        public async Task<List<Trening>> PretraziAsync(string? naziv, int? trenerId, DateTime? datumOd,
            DateTime? datumDo, int? posleSata, bool samoSaSlobodnimMestima)
        {
            var upit = _dbSet
                .Include(t => t.Trener)
                .Include(t => t.Rezervacije)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(naziv))
                upit = upit.Where(t => t.Naziv.Contains(naziv));

            if (trenerId.HasValue)
                upit = upit.Where(t => t.TrenerId == trenerId.Value);

            if (datumOd.HasValue)
                upit = upit.Where(t => t.DatumIVreme >= datumOd.Value);

            if (datumDo.HasValue)
            {
                var krajDana = datumDo.Value.Date.AddDays(1);
                upit = upit.Where(t => t.DatumIVreme < krajDana);
            }

            if (posleSata.HasValue)
                upit = upit.Where(t => t.DatumIVreme.Hour >= posleSata.Value);

            if (samoSaSlobodnimMestima)
                upit = upit.Where(t =>
                    t.Rezervacije.Count(r => r.Status == StatusRezervacije.Aktivna) < t.Kapacitet);

            return await upit.OrderBy(t => t.DatumIVreme).ToListAsync();
        }
    }
}