namespace Domain;

public interface IDeckRepository
{
    public Task<IReadOnlyList<Deck>> GetAllAsync(CancellationToken ct = default);
    public Task SaveAsync(Deck deck, CancellationToken ct = default);
    public Task DeleteAsync(DeckId id, CancellationToken ct = default);
}