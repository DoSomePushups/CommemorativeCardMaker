namespace Domain;

public interface ICardRepository
{
    public Task<IReadOnlyList<CompletionCard>> GetByIdsAsync(IEnumerable<CardId> ids, CancellationToken ct = default);
    public Task UpsertAsync(CompletionCard card, CancellationToken ct = default);
    public Task RemoveAsync(CardId id, CancellationToken ct = default);
}