using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class TeretanaContext : IdentityDbContext
    {
        public TeretanaContext(DbContextOptions<TeretanaContext> options) : base(options) { }

        public DbSet<Osoba> Osobe { get; set; }
        public DbSet<Trener> Treneri { get; set; }
        public DbSet<Trening> Treninzi { get; set; }

        public DbSet<Clan> Clanovi { get; set; }
        public DbSet<Rezervacija> Rezervacije { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TeretanaContext).Assembly);
            modelBuilder.Seed();
        }
    }
}
