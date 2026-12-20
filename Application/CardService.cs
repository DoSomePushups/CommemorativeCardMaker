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

    public async Task<ICard> CreateAsync(
        string name,
        CardKind kind,
        DeckId? targetDeckId = null,
        CancellationToken ct = default)
    {
        ICard card = CreateCard(name, kind);

        var main = await decks.FindMainAsync(ct)
            ?? throw new InvalidOperationException("Main deck wasn't found");

        var target = targetDeckId is { } targetId && targetId != main.Id
            ? await decks.FindByIdAsync(targetId, ct)
                ?? throw new InvalidOperationException($"Deck with id {targetId} wasn't found")
            : null;
        await cards.UpsertAsync(card, ct);
        main.AddCard(card.Id);
        target?.AddCard(card.Id);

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
        var allDecks = await decks.GetAllDecksAsync(ct);

        foreach (var deck in allDecks.Where(deck => deck.Cards.Contains(id)))
            deck.RemoveCard(id);

        await cards.RemoveAsync(id, ct);
        await library.SaveAsync(ct);
    }

    public async Task<IReadOnlyList<ICard>> SearchAsync(
        CardFilter filter,
        IEnumerable<CardId>? ids = null,
        CancellationToken ct = default)
    {
        var candidates = ids is null
            ? await cards.GetAllCardsAsync(ct)
            : await cards.GetByIdsAsync(ids, ct);

        return [.. candidates.Where(card => CardFilterMatcher.Matches(card, filter))];
    }

    public async Task<IReadOnlyList<string>> GetKnownValuesAsync(
        AttributeKind kind,
        CancellationToken ct = default)
    {
        var all = await cards.GetAllCardsAsync(ct);

        return
        [
            .. all
            .Select(card => card.Attributes.GetValueOrDefault(kind))
            .OfType<CardAttribute<string>>()
            .Select(attribute => attribute.Value)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct()
            .OrderBy(value => value)
        ];
    }

#pragma warning disable CS8524
    private static ICard CreateCard(string name, CardKind kind) => kind switch
    {
        CardKind.Completion => new CompletionCard(name),
        CardKind.Photo => new PhotoCard(name)
    };
#pragma warning restore CS8524
}
