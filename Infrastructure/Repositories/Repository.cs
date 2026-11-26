using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly TeretanaContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(TeretanaContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T?> VratiPoIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<List<T>> VratiSveAsync() => await _dbSet.ToListAsync();

        public async Task DodajAsync(T entitet) => await _dbSet.AddAsync(entitet);

        public void Obrisi(T entitet) => _dbSet.Remove(entitet);
    }
}