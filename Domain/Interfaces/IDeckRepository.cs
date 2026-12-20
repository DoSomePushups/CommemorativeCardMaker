namespace Domain;

public interface IDeckRepository
{
    public Task<IReadOnlyList<Deck>> GetAllDecksAsync(CancellationToken ct = default);
    public Task<Deck?> FindByIdAsync(DeckId id, CancellationToken ct = default);
    public Task<Deck?> FindMainAsync(CancellationToken ct = default);
    public Task UpsertAsync(Deck deck, CancellationToken ct = default);
    public Task RemoveAsync(DeckId id, CancellationToken ct = default);
}