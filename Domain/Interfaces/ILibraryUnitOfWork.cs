namespace Domain;

public interface ILibraryUnitOfWork
{
    public Task CommitAsync(CancellationToken ct = default);
}