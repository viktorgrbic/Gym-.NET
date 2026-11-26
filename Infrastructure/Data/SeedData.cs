using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            // Id-jevi u Osobe su zajednički za trenere i članove (TPH): treneri 1-3, članovi 4-8
            modelBuilder.Entity<Trener>().HasData(
                new Trener { Id = 1, Ime = "Milan", Prezime = "Stanković", Email = "milan.stankovic@teretana.rs", Specijalnost = "Joga i pilates" },
                new Trener { Id = 2, Ime = "Ivana", Prezime = "Savić", Email = "ivana.savic@teretana.rs", Specijalnost = "Kardio i HIIT" },
                new Trener { Id = 3, Ime = "Dušan", Prezime = "Nikolić", Email = "dusan.nikolic@teretana.rs", Specijalnost = "Trening snage" }
            );

            modelBuilder.Entity<Clan>().HasData(
                new Clan { Id = 4, Ime = "Marko", Prezime = "Jovanović", Email = "marko.jovanovic@example.com", DatumUclanjenja = new DateTime(2025, 1, 15), TipClanarine = "Premium" },
                new Clan { Id = 5, Ime = "Ana", Prezime = "Petrović", Email = "ana.petrovic@example.com", DatumUclanjenja = new DateTime(2025, 3, 10), TipClanarine = "Osnovna" },
                new Clan { Id = 6, Ime = "Nikola", Prezime = "Ilić", Email = "nikola.ilic@example.com", DatumUclanjenja = new DateTime(2025, 6, 1), TipClanarine = "Premium" },
                new Clan { Id = 7, Ime = "Jelena", Prezime = "Marković", Email = "jelena.markovic@example.com", DatumUclanjenja = new DateTime(2026, 2, 20), TipClanarine = "Studentska" },
                new Clan { Id = 8, Ime = "Stefan", Prezime = "Đorđević", Email = "stefan.djordjevic@example.com", DatumUclanjenja = new DateTime(2026, 9, 5), TipClanarine = "Premium" }
            );

            // Datumi su u budućnosti, da bi pravilo "ne može trening koji je počeo" radilo
            modelBuilder.Entity<Trening>().HasData(
                new Trening { Id = 1, Naziv = "Jutarnja joga", DatumIVreme = new DateTime(2026, 12, 3, 7, 0, 0), TrajanjeMin = 60, Kapacitet = 15, TrenerId = 1 },
                new Trening { Id = 2, Naziv = "Funkcionalni trening", DatumIVreme = new DateTime(2026, 12, 3, 18, 30, 0), TrajanjeMin = 45, Kapacitet = 10, TrenerId = 2 },
                new Trening { Id = 3, Naziv = "Spinning", DatumIVreme = new DateTime(2026, 12, 4, 19, 0, 0), TrajanjeMin = 45, Kapacitet = 3, TrenerId = 2 },
                new Trening { Id = 4, Naziv = "Pilates", DatumIVreme = new DateTime(2026, 12, 7, 19, 30, 0), TrajanjeMin = 60, Kapacitet = 12, TrenerId = 1 },
                new Trening { Id = 5, Naziv = "Trening snage", DatumIVreme = new DateTime(2026, 12, 8, 20, 0, 0), TrajanjeMin = 60, Kapacitet = 12, TrenerId = 3 },
                new Trening { Id = 6, Naziv = "CrossFit", DatumIVreme = new DateTime(2026, 12, 10, 18, 30, 0), TrajanjeMin = 60, Kapacitet = 8, TrenerId = 3 },
                new Trening { Id = 7, Naziv = "HIIT", DatumIVreme = new DateTime(2026, 12, 9, 18, 0, 0), TrajanjeMin = 40, Kapacitet = 10, TrenerId = 2 }
            );

            // Spinning (Id 3) ima kapacitet 3 i 3 aktivne rezervacije: pun je, za test pravila kapaciteta
            modelBuilder.Entity<Rezervacija>().HasData(
                new Rezervacija { ClanId = 4, TreningId = 3, DatumRezervacije = new DateTime(2026, 11, 20), Status = StatusRezervacije.Aktivna },
                new Rezervacija { ClanId = 5, TreningId = 3, DatumRezervacije = new DateTime(2026, 11, 21), Status = StatusRezervacije.Aktivna },
                new Rezervacija { ClanId = 6, TreningId = 3, DatumRezervacije = new DateTime(2026, 11, 22), Status = StatusRezervacije.Aktivna },
                new Rezervacija { ClanId = 4, TreningId = 2, DatumRezervacije = new DateTime(2026, 11, 23), Status = StatusRezervacije.Aktivna },
                new Rezervacija { ClanId = 7, TreningId = 2, DatumRezervacije = new DateTime(2026, 11, 24), Status = StatusRezervacije.Aktivna },
                new Rezervacija { ClanId = 5, TreningId = 1, DatumRezervacije = new DateTime(2026, 11, 22), Status = StatusRezervacije.Otkazana },
                new Rezervacija { ClanId = 6, TreningId = 5, DatumRezervacije = new DateTime(2026, 11, 25), Status = StatusRezervacije.Aktivna }
            );
        }
    }
}
