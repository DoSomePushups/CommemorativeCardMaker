using Domain;

namespace ApplicationLayer;

public sealed class DeckService(IDeckRepository decks, ILibrarySaver library)
{
    public Task<IReadOnlyList<Deck>> GetAllAsync(CancellationToken ct = default)
        => decks.GetAllDecksAsync(ct);

    public async Task<Deck> GetAsync(DeckId id, CancellationToken ct = default)
        => await decks.FindByIdAsync(id, ct)
            ?? throw new InvalidOperationException($"Deck with id {id} wasn't found");

    public async Task<Deck> CreateAsync(
        string name, DeckStyle style = DeckStyle.Default, CancellationToken ct = default)
    {
        var deck = new Deck(name, style);

        await decks.UpsertAsync(deck, ct);
        await library.SaveAsync(ct);

        return deck;
    }

    public async Task AddCardAsync(DeckId deckId, CardId cardId, CancellationToken ct = default)
    {
        var deck = await GetAsync(deckId, ct);

        deck.AddCard(cardId);
        await library.SaveAsync(ct);
    }

    public async Task DeleteAsync(DeckId id, CancellationToken ct = default)
    {
        await decks.RemoveAsync(id, ct);
        await library.SaveAsync(ct);
    }

    public async Task ChangeStyleAsync(DeckId id, DeckStyle style, CancellationToken ct = default)
    {
        var deck = await GetAsync(id, ct);
        deck.ChangeStyle(style);
        await library.SaveAsync(ct);
    }
}