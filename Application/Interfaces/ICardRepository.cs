using Domain;

namespace CardMaker.Application;

public interface ICardRepository
{
    Task<IReadOnlyList<BasicCard>> GetByIdsAsync(IEnumerable<CardId> ids, CancellationToken ct = default);
    Task SaveAsync(BasicCard card, CancellationToken ct = default);
    Task DeleteAsync(CardId id, CancellationToken ct = default);
}