using Domain;
using Infrastructure;

namespace ApplicationLayer;

public sealed class LibraryStore(JsonLibraryStorage storage)
    : IDeckRepository, ICardRepository, ILibrarySaver
{
    private readonly SemaphoreSlim _lock = new(1, 1);
    private Model? _model;

    public async Task<IReadOnlyList<ICard>> GetAllCardsAsync(CancellationToken ct)
    {
        var model = await GetModelAsync(ct);
        return [.. model.Cards.Values];
    }

    public async Task<IReadOnlyList<Deck>> GetAllDecksAsync(CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);
        return [.. model.Decks.Values];
    }

    public async Task<ICard?> FindByIdAsync(CardId id, CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);
        return model.Cards.GetValueOrDefault(id);
    }

    public async Task<Deck?> FindByIdAsync(DeckId id, CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);
        return model.Decks.GetValueOrDefault(id);
    }

    public async Task<Deck?> FindMainAsync(CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);
        return model.Main;
    }

    public async Task UpsertAsync(Deck deck, CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);

        if (deck.IsMain && model.Main is not null && model.Main.Id != deck.Id)
            throw new InvalidOperationException("Library already has a main deck");

        model.Decks[deck.Id] = deck;

        if (deck.IsMain)
            model.Main = deck;
    }

    public async Task RemoveAsync(DeckId id, CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);

        if (model.Decks.GetValueOrDefault(id) is { IsMain: true })
            throw new InvalidOperationException("The main deck can't be deleted");

        model.Decks.Remove(id);
    }

    public async Task<IReadOnlyList<ICard>> GetByIdsAsync(
        IEnumerable<CardId> ids,
        CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);
        return [.. ids.Select(id => model.Cards.GetValueOrDefault(id)).OfType<ICard>()];
    }

    public async Task UpsertAsync(ICard card, CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);
        model.Cards[card.Id] = card;
    }

    public async Task RemoveAsync(CardId id, CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);
        model.Cards.Remove(id);
    }

    public async Task SaveAsync(CancellationToken ct = default)
    {
        var model = await GetModelAsync(ct);

        await _lock.WaitAsync(ct);
        try
        {
            var library = new LibraryDto(
                LibraryDto.CurrentVersion,
                [.. model.Cards.Values.Select(CardMapper.ConvertToDto)],
                [.. model.Decks.Values.Select(DeckMapper.ConvertToDto)]);

            await storage.SaveAsync(library, ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<Model> GetModelAsync(CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            return _model ??= await LoadModelAsync(ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<Model> LoadModelAsync(CancellationToken ct)
    {
        var library = await storage.LoadAsync(ct);
        var model = new Model();

        foreach (var dto in library.Cards)
        {
            var card = CardMapper.ConvertToDomain(dto);
            model.Cards.Add(card.Id, card);
        }

        foreach (var dto in library.Decks)
            TrackDeck(model, DeckMapper.ConvertToDomain(dto));

        return model;
    }

    private static void TrackDeck(Model model, Deck deck)
    {
        model.Decks.Add(deck.Id, deck);

        if (!deck.IsMain)
            return;

        if (model.Main is not null)
            throw new InvalidOperationException("Library contains more than one main deck");

        model.Main = deck;
    }

    private sealed class Model
    {
        public Dictionary<DeckId, Deck> Decks { get; } = [];
        public Dictionary<CardId, ICard> Cards { get; } = [];
        public Deck? Main { get; set; }
    }
}