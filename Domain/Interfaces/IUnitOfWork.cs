namespace Domain.Interfaces
{
    public interface IUnitOfWork
    {
        ITrenerRepository Treneri { get; }
        ITreningRepository Treninzi { get; }

        Task<int> SacuvajAsync();
    }
}
