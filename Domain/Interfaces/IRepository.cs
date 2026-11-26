namespace Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> VratiPoIdAsync(int id);
        Task<List<T>> VratiSveAsync();
        Task DodajAsync(T entitet);
        void Obrisi(T entitet);
    }
}