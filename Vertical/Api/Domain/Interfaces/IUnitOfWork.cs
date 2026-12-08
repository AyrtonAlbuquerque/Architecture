namespace Api.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        void Save();
        Task SaveAsync(CancellationToken ct = default);
    }
}