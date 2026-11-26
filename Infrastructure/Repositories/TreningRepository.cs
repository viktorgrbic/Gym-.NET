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
    }
}