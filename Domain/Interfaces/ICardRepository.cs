namespace Domain;

public interface ICardRepository
{
    public Task<ICard?> FindByIdAsync(CardId id, CancellationToken ct = default);
    public Task<IReadOnlyList<ICard>> GetByIdsAsync(IEnumerable<CardId> ids, CancellationToken ct = default);
    public Task UpsertAsync(ICard card, CancellationToken ct = default);
    public Task RemoveAsync(CardId id, CancellationToken ct = default);
    public Task<IReadOnlyList<ICard>> GetAllCardsAsync(CancellationToken ct = default);
}