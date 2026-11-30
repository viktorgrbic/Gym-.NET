namespace Domain.Interfaces
{
    public interface IUnitOfWork
    {
        ITrenerRepository Treneri { get; }
        ITreningRepository Treninzi { get; }
        IClanRepository Clanovi { get; }
        IRezervacijaRepository Rezervacije { get; }

        Task<int> SacuvajAsync();
    }
}
