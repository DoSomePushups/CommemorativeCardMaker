namespace Domain;

public interface ICardRepository
{
    public Task<IReadOnlyList<CompletionCard>> GetByIdsAsync(IEnumerable<CardId> ids, CancellationToken ct = default);
    public Task SaveAsync(CompletionCard card, CancellationToken ct = default);
    public Task DeleteAsync(CardId id, CancellationToken ct = default);
}