using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class RezervacijaRepository : IRezervacijaRepository
    {
        private readonly TeretanaContext _context;

        public RezervacijaRepository(TeretanaContext context)
        {
            _context = context;
        }

        public async Task<Rezervacija?> VratiAsync(int clanId, int treningId) =>
            await _context.Rezervacije
                .Include(r => r.Trening)
                .FirstOrDefaultAsync(r => r.ClanId == clanId && r.TreningId == treningId);

        public async Task<List<Rezervacija>> VratiZaClanaAsync(int clanId) =>
            await _context.Rezervacije
                .AsNoTracking()
                .Include(r => r.Trening)
                .Where(r => r.ClanId == clanId)
                .OrderBy(r => r.Trening!.DatumIVreme)
                .ToListAsync();

        public async Task<int> BrojAktivnihAsync(int treningId) =>
            await _context.Rezervacije
                .CountAsync(r => r.TreningId == treningId && r.Status == StatusRezervacije.Aktivna);

        public async Task DodajAsync(Rezervacija rezervacija) =>
            await _context.Rezervacije.AddAsync(rezervacija);
    }
}
