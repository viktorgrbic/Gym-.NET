using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ITreningRepository : IRepository<Trening>
    {
        Task<Trening?> VratiSaRezervacijamaAsync(int id);

        Task<List<Trening>> PretraziAsync(string? naziv, int? trenerId, DateTime? datumOd,
           DateTime? datumDo, int? posleSata, bool samoSaSlobodnimMestima);
    }
}