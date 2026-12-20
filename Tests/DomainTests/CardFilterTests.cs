using ApplicationLayer;
using Domain;
using Infrastructure;

namespace DomainTests;

public class CardFilterTests
{
    [Fact]
    public async Task EmptyFilterReturnsEveryCard()
    {
        var store = CreateStore();
        await store.UpsertAsync(new CompletionCard("Book"));
        await store.UpsertAsync(new PhotoCard("Trip"));

        var found = await CreateService(store).SearchAsync(CardFilter.Empty);

        Assert.Equal(2, found.Count);
    }

    [Fact]
    public async Task TextSearchIsCaseInsensitive()
    {
        var store = CreateStore();
        await store.UpsertAsync(new CompletionCard("Маленький принц"));
        await store.UpsertAsync(new CompletionCard("Кровавый меридиан"));

        var found = await CreateService(store).SearchAsync(new CardFilter(Text: "ПРИНЦ"));

        Assert.Single(found);
    }

    [Fact]
    public async Task CategoryAndRatingExcludeCardsWithoutThem()
    {
        var store = CreateStore();
        var matching = new CompletionCard("Dune", attributes:
        [
            new CategoryAttribute(WorkCategory.Book),
            new RatingAttribute(9)
        ]);

        await store.UpsertAsync(matching);
        await store.UpsertAsync(new CompletionCard("Solaris", attributes:
        [
            new CategoryAttribute(WorkCategory.Book),
            new RatingAttribute(5)
        ]));
        await store.UpsertAsync(new PhotoCard("Trip"));

        var found = await CreateService(store)
            .SearchAsync(new CardFilter(Category: WorkCategory.Book, MinRating: 8));

        Assert.Single(found);
        Assert.Equal(matching.Id, found[0].Id);
    }

    [Fact]
    public async Task KnownValuesAreDistinctAndSorted()
    {
        var store = CreateStore();
        await store.UpsertAsync(new CompletionCard("Second", attributes: [new AuthorAttribute("Булгаков")]));
        await store.UpsertAsync(new CompletionCard("First", attributes: [new AuthorAttribute("Астафьев")]));
        await store.UpsertAsync(new CompletionCard("Third", attributes: [new AuthorAttribute("Булгаков")]));

        var values = await CreateService(store).GetKnownValuesAsync(AttributeKind.Author);

        Assert.Equal(["Астафьев", "Булгаков"], values);
    }

    private static LibraryStore CreateStore()
        => new(new JsonLibraryStorage(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json")));

    private static CardService CreateService(LibraryStore store) => new(store, store, store);
}