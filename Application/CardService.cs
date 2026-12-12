using Domain;

namespace ApplicationLayer;

public sealed class CardService(
    ICardRepository cards,
    IDeckRepository decks,
    ILibrarySaver library)
{
    public async Task<ICard> GetAsync(CardId id, CancellationToken ct = default)
    => await cards.FindByIdAsync(id, ct)
        ?? throw new InvalidOperationException($"Card with id {id} wasn't found");

    public Task<IReadOnlyList<ICard>> GetByIdsAsync(
        IEnumerable<CardId> ids, CancellationToken ct = default)
        => cards.GetByIdsAsync(ids, ct);

    public async Task<CompletionCard> CreateAsync(
        string name,
        DeckId? targetDeckId = null,
        CancellationToken ct = default)
    {
        var card = new CompletionCard(name);
        await cards.UpsertAsync(card, ct);

        var main = await decks.FindMainAsync(ct)
            ?? throw new InvalidOperationException("Main deck wasn't found");

        main.AddCard(card.Id);
        await AddToTargetAsync(card.Id, targetDeckId, main.Id, ct);

        await library.SaveAsync(ct);
        return card;
    }

    public async Task SaveAsync(ICard card, CancellationToken ct = default)
    {
        await cards.UpsertAsync(card, ct);
        await library.SaveAsync(ct);
    }

    public async Task DeleteAsync(CardId id, CancellationToken ct = default)
    {
        var allDecks = await decks.GetAllAsync(ct);

        foreach (var deck in allDecks.Where(deck => deck.Cards.Contains(id)))
            deck.RemoveCard(id);

        await cards.RemoveAsync(id, ct);
        await library.SaveAsync(ct);
    }

    private async Task AddToTargetAsync(
        CardId cardId,
        DeckId? targetDeckId,
        DeckId mainId,
        CancellationToken ct)
    {
        if (targetDeckId is not { } target || target == mainId)
            return;

        var deck = await decks.FindByIdAsync(target, ct)
            ?? throw new InvalidOperationException($"Deck with id {target} wasn't found");

        deck.AddCard(cardId);
    }
}