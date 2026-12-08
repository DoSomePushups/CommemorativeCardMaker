using Domain;
using Infrastructure;

namespace ApplicationLayer;

public sealed class CardRepository(JsonLibraryStorage storage) : ICardRepository
{
    public async Task<IReadOnlyList<CompletionCard>> GetByIdsAsync(
        IEnumerable<CardId> ids, CancellationToken ct = default)
    {
        var library = await storage.LoadAsync(ct);
        var byId = library.Cards.DistinctBy(c => c.Id).ToDictionary(c => c.Id);

        return [.. ids
            .Where(id => byId.ContainsKey(id.Value))
            .Select(id => CardMapper.ConvertToDomain(byId[id.Value]))];
    }

    public async Task SaveAsync(CompletionCard card, CancellationToken ct = default)
    {
        var library = await storage.LoadAsync(ct);
        library.Cards.RemoveAll(c => c.Id == card.Id.Value);
        library.Cards.Add(CardMapper.ConvertToDto(card));
        await storage.SaveAsync(library, ct);
    }

    public async Task DeleteAsync(CardId id, CancellationToken ct = default)
    {
        var library = await storage.LoadAsync(ct);
        library.Cards.RemoveAll(c => c.Id == id.Value);
        await storage.SaveAsync(library, ct);
    }
}