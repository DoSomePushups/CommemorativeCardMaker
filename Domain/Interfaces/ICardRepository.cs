namespace Domain;

public interface ICardRepository
{
    Task<IReadOnlyList<CompletionCard>> GetByIdsAsync(IEnumerable<CardId> ids, CancellationToken ct = default);
    Task SaveAsync(CompletionCard card, CancellationToken ct = default);
    Task DeleteAsync(CardId id, CancellationToken ct = default);
}