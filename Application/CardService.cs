using Domain;

namespace ApplicationLayer;

public sealed class CardService(ICardRepository cards, IDeckRepository decks)
{
    public Task<IReadOnlyList<CompletionCard>> GetByIdsAsync(
        IEnumerable<CardId> ids, CancellationToken ct = default)
        => cards.GetByIdsAsync(ids, ct);

    public async Task<CompletionCard> CreateAsync(string name, CancellationToken ct = default)
    {
        var card = new CompletionCard(name);
        await cards.SaveAsync(card, ct);

        var all = await decks.GetAllAsync(ct);
        var main = all.FirstOrDefault(deck => deck.IsMain)
            ?? throw new InvalidOperationException("Main deck wasn't found");
        main.AddCard(card.Id);
        await decks.SaveAsync(main, ct);
        return card;
    }

    public async Task SaveAsync(CompletionCard card, CancellationToken ct = default)
        => await cards.SaveAsync(card, ct);

    public async Task DeleteAsync(CardId id, CancellationToken ct = default)
    {
        var allDecks = await decks.GetAllAsync(ct);

        foreach (var deck in allDecks.Where(deck => deck.Cards.Contains(id)))
        {
            deck.RemoveCard(id);
            await decks.SaveAsync(deck, ct);
        }

        await cards.DeleteAsync(id, ct);
    }
}