using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IRezervacijaRepository
    {
        Task<Rezervacija?> VratiAsync(int clanId, int treningId);
        Task<List<Rezervacija>> VratiZaClanaAsync(int clanId);
        Task<int> BrojAktivnihAsync(int treningId);
        Task DodajAsync(Rezervacija rezervacija);
    }
}
