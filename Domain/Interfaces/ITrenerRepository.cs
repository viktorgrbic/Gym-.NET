using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ITrenerRepository : IRepository<Trener>
    {
        Task<Trener?> VratiSaTreninzimaAsync(int id);
        Task<bool> EmailPostojiAsync(string email);

        Task<Trener?> VratiPoEmailuAsync(string email);
    }
}
