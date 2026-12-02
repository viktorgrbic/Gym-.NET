using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ClanRepository : Repository<Clan>, IClanRepository
    {
        public ClanRepository(TeretanaContext context) : base(context) { }

        public async Task<Clan?> VratiSaRezervacijamaAsync(int id) => await _dbSet.Include(c => c.Rezervacije).FirstOrDefaultAsync(c => c.Id == id);

        // proverava sve osobe i trenere jer je email jedinstven u celoj tabeli Osobe
        public async Task<bool> EmailPostojiAsync(string email, int izuzmiId = 0) => await _context.Osobe.AnyAsync(o => o.Email == email && o.Id != izuzmiId);


        // trazi clana po emailu (veza naloga iz tokena i zapisa clana)
        public async Task<Clan?> VratiPoEmailuAsync(string email) => await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
    }
}
