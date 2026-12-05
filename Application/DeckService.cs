using Domain;

namespace CardMaker.Application;

public sealed class DeckService(IDeckRepository decks)
{
    public Task<IReadOnlyList<Deck>> GetAllAsync(CancellationToken ct = default)
        => decks.GetAllAsync(ct);

    public async Task<Deck> GetAsync(DeckId id, CancellationToken ct = default)
    {
        var all = await decks.GetAllAsync(ct);
        return all.FirstOrDefault(d => d.Id == id)
            ?? throw new InvalidOperationException($"Deck with id {id} wasn't found");
    }

    public async Task<Deck> CreateAsync(
        string name, DeckStyle style = DeckStyle.Default, CancellationToken ct = default)
    {
        var deck = new Deck(name, style);
        await decks.SaveAsync(deck, ct);
        return deck;
    }

    public async Task AddCardAsync(DeckId deckId, CardId cardId, CancellationToken ct = default)
    {
        var deck = await GetAsync(deckId, ct);
        deck.AddCard(cardId);
        await decks.SaveAsync(deck, ct);
    }

    public async Task DeleteAsync(DeckId id, CancellationToken ct = default)
    {
        var deck = await GetAsync(id, ct);
        if (deck.Style == DeckStyle.Main)
            throw new InvalidOperationException("The main deck can't be deleted");
        await decks.DeleteAsync(id, ct);
    }
}