using ApplicationLayer;
using Domain;
using Infrastructure;

namespace DomainTests;

public class LibraryStorageTests : IDisposable
{
    private readonly string directory = Path.Combine(AppContext.BaseDirectory, "test-data", Guid.NewGuid().ToString());
    private string FilePath => Path.Combine(directory, "library.json");
    private LibraryStore OpenStore() => new(new JsonLibraryStorage(FilePath));

    [Theory]
    [InlineData(CardKind.Completion)]
    [InlineData(CardKind.Photo)]
    public async Task CreateCardPersistsItsKindInMainAndTargetDeck(CardKind kind)
    {
        var store = OpenStore();
        var main = new Deck("Main", isMain: true);
        var target = new Deck("Target");
        await store.UpsertAsync(main);
        await store.UpsertAsync(target);
        var card = await new CardService(store, store, store).CreateAsync("New", kind, target.Id);

        var reloaded = OpenStore();
        var loaded = await reloaded.FindByIdAsync(card.Id);
        Assert.NotNull(loaded);
        Assert.Equal(kind, loaded.Kind);
        Assert.Contains(card.Id, (await reloaded.FindByIdAsync(main.Id))!.Cards);
        Assert.Contains(card.Id, (await reloaded.FindByIdAsync(target.Id))!.Cards);
    }

    [Fact]
    public async Task MissingTargetDoesNotLeaveCardInMemory()
    {
        var store = OpenStore();
        var main = new Deck("Main", isMain: true);
        await store.UpsertAsync(main);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new CardService(store, store, store).CreateAsync("New", CardKind.Photo, new DeckId(Guid.NewGuid())));
        Assert.Empty(main.Cards);
    }

    [Fact]
    public async Task CardsAndDeckMembershipSurviveReload()
    {
        var store = OpenStore();
        var date = new DateOnly(2024, 2, 29);
        var completion = new CompletionCard("Book", createdAt: date).AddAttribute(new RatingAttribute(8));
        var photo = new PhotoCard("Holiday", createdAt: date).AddAttribute(new PhotoAttribute("photo.jpg"));
        var deck = new Deck("Trips").AddCard(completion.Id).AddCard(photo.Id);
        await store.UpsertAsync(completion);
        await store.UpsertAsync(photo);
        await store.UpsertAsync(deck);
        await store.SaveAsync();

        var reloaded = OpenStore();
        var loadedCompletion = Assert.IsType<CompletionCard>(await reloaded.FindByIdAsync(completion.Id));
        var loadedPhoto = Assert.IsType<PhotoCard>(await reloaded.FindByIdAsync(photo.Id));
        var loadedDeck = await reloaded.FindByIdAsync(deck.Id);
        Assert.Equal(date, loadedCompletion.CreatedAt);
        Assert.Equal(8, loadedCompletion.Rating);
        Assert.Equal(date, loadedPhoto.CreatedAt);
        Assert.Equal("photo.jpg", loadedPhoto.Photo);
        Assert.NotNull(loadedDeck);
        Assert.Contains(completion.Id, loadedDeck.Cards);
        Assert.Contains(photo.Id, loadedDeck.Cards);
    }

    [Theory]
    [InlineData("Completion")]
    [InlineData("Photo")]
    public async Task LegacyCardWithoutCreationDateGetsTodaysDate(string kind)
    {
        Directory.CreateDirectory(directory);
        var id = Guid.NewGuid();
        await File.WriteAllTextAsync(FilePath, $$"""{"Version":1,"Cards":[{"Id":"{{id}}","Kind":"{{kind}}","Name":"Old card","Attributes":[]}],"Decks":[]}""");
        var before = DateOnly.FromDateTime(DateTime.Today);
        var card = await OpenStore().FindByIdAsync(new CardId(id));
        var after = DateOnly.FromDateTime(DateTime.Today);
        Assert.NotNull(card);
        Assert.True(card.CreatedAt == before || card.CreatedAt == after);
        Assert.Empty(card.Attributes);
    }

    [Fact]
    public async Task DeletingCardRemovesItFromAllDecksAfterReload()
    {
        var store = OpenStore();
        var card = new CompletionCard("Book");
        var first = new Deck("First").AddCard(card.Id);
        var second = new Deck("Second").AddCard(card.Id);
        await store.UpsertAsync(card);
        await store.UpsertAsync(first);
        await store.UpsertAsync(second);
        await new CardService(store, store, store).DeleteAsync(card.Id);

        var reloaded = OpenStore();
        Assert.Null(await reloaded.FindByIdAsync(card.Id));
        Assert.Empty((await reloaded.FindByIdAsync(first.Id))!.Cards);
        Assert.Empty((await reloaded.FindByIdAsync(second.Id))!.Cards);
    }

    public void Dispose()
    {
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
    }
}
