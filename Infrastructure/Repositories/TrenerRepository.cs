using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TrenerRepository : Repository<Trener>, ITrenerRepository
    {
        public TrenerRepository(TeretanaContext context) : base(context) { }

        public async Task<Trener?> VratiSaTreninzimaAsync(int id) =>
            await _dbSet.Include(t => t.Treninzi).FirstOrDefaultAsync(t => t.Id == id);

        public async Task<bool> EmailPostojiAsync(string email) =>
            await _context.Osobe.AnyAsync(o => o.Email == email);



       
        public async Task<Trener?> VratiPoEmailuAsync(string email) =>
            await _dbSet.FirstOrDefaultAsync(t => t.Email == email);
    }
}
