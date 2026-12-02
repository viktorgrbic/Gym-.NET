using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IClanRepository : IRepository<Clan>
    {
        Task<Clan?> VratiSaRezervacijamaAsync(int id);
        Task<bool> EmailPostojiAsync(string email, int izuzmiId = 0);


        Task<Clan?> VratiPoEmailuAsync(string email);
    }
}
