namespace Domain;

public interface ILibrarySaver
{
    public Task SaveAsync(CancellationToken ct = default);
}