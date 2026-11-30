using Domain.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TeretanaContext _context;

        public ITrenerRepository Treneri { get; }
        public ITreningRepository Treninzi { get; }
        public IClanRepository Clanovi { get; }

        public UnitOfWork(TeretanaContext context)
        {
            _context = context;
            Treneri = new TrenerRepository(context);
            Treninzi = new TreningRepository(context);
            Clanovi = new ClanRepository(context);
        }

        public async Task<int> SacuvajAsync() => await _context.SaveChangesAsync();
    }
}