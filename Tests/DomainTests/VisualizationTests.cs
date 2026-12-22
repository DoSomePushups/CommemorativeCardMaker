using ApplicationLayer;
using Domain;
using Infrastructure;

namespace DomainTests;

public class VisualizationTests
{
    [Fact]
    public async Task TierListPutsRatedCardsIntoTiersAndSkipsUnrated()
    {
        var store = CreateStore();
        var deck = new Deck("Deck");

        await AddRatedAsync(store, deck, "Ten", 10);
        await AddRatedAsync(store, deck, "Eight", 8);
        await AddRatedAsync(store, deck, "One", 1);
        await AddCardAsync(store, deck, new CompletionCard("Unrated"));

        var groups = await CreateService(store)
            .GroupAsync(deck.Id, VisualizationKind.TierList, CardFilter.Empty);

        Assert.Equal(["S", "A", "B", "C", "D", "E", "F"], groups.Select(group => group.Title));
        Assert.Equal([1, 1, 0, 0, 0, 1, 0], groups.Select(group => group.Cards.Count));
    }

    [Fact]
    public async Task TimelineOrdersYearsAscendingAndSkipsUndated()
    {
        var store = CreateStore();
        var deck = new Deck("Deck");

        await AddDatedAsync(store, deck, "Late", new DateOnly(2026, 5, 1));
        await AddDatedAsync(store, deck, "Early", new DateOnly(2024, 1, 1));
        await AddCardAsync(store, deck, new CompletionCard("Undated"));

        var groups = await CreateService(store)
            .GroupAsync(deck.Id, VisualizationKind.Timeline, CardFilter.Empty);

        Assert.Equal(["2024", "2026"], groups.Select(group => group.Title));
    }

    [Fact]
    public async Task CategoryFilterNarrowsTheVisualization()
    {
        var store = CreateStore();
        var deck = new Deck("Deck");

        await AddCardAsync(store, deck, new CompletionCard("Book", attributes:
        [
            new RatingAttribute(9),
            new CategoryAttribute(WorkCategory.Book)
        ]));
        await AddCardAsync(store, deck, new CompletionCard("Game", attributes:
        [
            new RatingAttribute(9),
            new CategoryAttribute(WorkCategory.Game)
        ]));

        var groups = await CreateService(store).GroupAsync(
            deck.Id,
            VisualizationKind.TierList,
            new CardFilter(Category: WorkCategory.Book));

        var tierA = groups.First(group => group.Title == "A");

        Assert.Equal("Book", tierA.Cards[0].Name);
        Assert.Single(tierA.Cards);
    }

    private static LibraryStore CreateStore()
        => new(new JsonLibraryStorage(Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.json")));

    private static VisualizationService CreateService(LibraryStore store)
        => new(new DeckService(store, store), new CardService(store, store, store));

    private static Task AddRatedAsync(LibraryStore store, Deck deck, string name, int rating)
        => AddCardAsync(store, deck, new CompletionCard(name, attributes: [new RatingAttribute(rating)]));

    private static Task AddDatedAsync(LibraryStore store, Deck deck, string name, DateOnly date)
        => AddCardAsync(store, deck, new CompletionCard(name, attributes: [new CompletionDateAttribute(date)]));

    private static async Task AddCardAsync(LibraryStore store, Deck deck, ICard card)
    {
        deck.AddCard(card.Id);
        await store.UpsertAsync(card);
        await store.UpsertAsync(deck);
    }
}