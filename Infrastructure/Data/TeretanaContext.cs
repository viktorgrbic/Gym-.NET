using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class TeretanaContext : DbContext
    {
        public TeretanaContext(DbContextOptions<TeretanaContext> options) : base(options) { }

        public DbSet<Osoba> Osobe { get; set; }
        public DbSet<Trener> Treneri { get; set; }
        public DbSet<Trening> Treninzi { get; set; }

        public DbSet<Clan> Clanovi { get; set; }
        public DbSet<Rezervacija> Rezervacije { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TeretanaContext).Assembly);
            modelBuilder.Seed();
        }
    }
}
