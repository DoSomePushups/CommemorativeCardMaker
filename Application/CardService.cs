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
        // Deck не умеет убирать карточки, поэтому пока только удаляем саму карточку.
        // Висячие Id в колодах репозиторий пропускает при чтении.
        await cards.DeleteAsync(id, ct);
    }
}