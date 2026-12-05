using CardMaker.Application;
using Domain;

namespace Infrastructure;

public sealed class JsonCardRepository(JsonLibraryStorage storage) : ICardRepository
{
    public async Task<IReadOnlyList<BasicCard>> GetByIdsAsync(
        IEnumerable<CardId> ids, CancellationToken ct = default)
    {
        var library = await storage.LoadAsync(ct);
        var byId = library.Cards.DistinctBy(c => c.Id).ToDictionary(c => c.Id);

        return ids
            .Where(id => byId.ContainsKey(id.Value))
            .Select(id => BasicCardMapper.ToDomain(byId[id.Value]))
            .ToList();
    }

    public async Task SaveAsync(BasicCard card, CancellationToken ct = default)
    {
        var library = await storage.LoadAsync(ct);
        library.Cards.RemoveAll(c => c.Id == card.Id.Value);
        library.Cards.Add(BasicCardMapper.ToDto(card));
        await storage.SaveAsync(library, ct);
    }

    public async Task DeleteAsync(CardId id, CancellationToken ct = default)
    {
        var library = await storage.LoadAsync(ct);
        library.Cards.RemoveAll(c => c.Id == id.Value);
        await storage.SaveAsync(library, ct);
    }
}