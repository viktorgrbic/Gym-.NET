using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ITreningRepository : IRepository<Trening>
    {
        Task<Trening?> VratiSaRezervacijamaAsync(int id);
    }
}