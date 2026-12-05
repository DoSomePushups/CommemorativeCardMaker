using Domain;

namespace CardMaker.Application;

public sealed class CardService(ICardRepository cards, IDeckRepository decks)
{
    public Task<IReadOnlyList<BasicCard>> GetByIdsAsync(
        IEnumerable<CardId> ids, CancellationToken ct = default)
        => cards.GetByIdsAsync(ids, ct);

    public async Task<BasicCard> CreateAsync(string name, CancellationToken ct = default)
    {
        var card = new BasicCard(name);
        await cards.SaveAsync(card, ct);

        var all = await decks.GetAllAsync(ct);
        var main = all.FirstOrDefault(d => d.Style == DeckStyle.Main);
        if (main is not null)
        {
            main.AddCard(card.Id);
            await decks.SaveAsync(main, ct);
        }
        return card;
    }

    public async Task SaveAsync(BasicCard card, CancellationToken ct = default)
        => await cards.SaveAsync(card, ct);

    public async Task DeleteAsync(CardId id, CancellationToken ct = default)
    {
        // Deck не умеет убирать карточки, поэтому пока только удаляем саму карточку.
        // Висячие Id в колодах репозиторий пропускает при чтении.
        await cards.DeleteAsync(id, ct);
    }
}