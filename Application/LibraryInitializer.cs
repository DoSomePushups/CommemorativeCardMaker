using Domain;

namespace ApplicationLayer;

public sealed class LibraryInitializer(
    IDeckRepository decks, 
    ICardRepository cards, 
    ILibrarySaver library)
{
    public async Task EnsureInitializedAsync(CancellationToken ct = default)
    {
        var existing = await decks.GetAllDecksAsync(ct);

        if (existing.Count > 0)
            return;

        var example = new CompletionCard("Маленький принц", attributes:
        [
            new AuthorAttribute("А. де Сент-Экзюпери"),
            new RatingAttribute(9),
            new CategoryAttribute(WorkCategory.Book)
        ]);

        var examplePhoto = new PhotoCard("Пример", attributes: [new PhotoAttribute("example.jpg")]);

        var main = new Deck("Main", DeckStyle.Main, isMain: true);
        main.AddCard(example.Id);
        main.AddCard(examplePhoto.Id);

        await cards.UpsertAsync(example, ct);
        await cards.UpsertAsync(examplePhoto, ct);
        await decks.UpsertAsync(main, ct);
        await library.SaveAsync(ct);
    }
}