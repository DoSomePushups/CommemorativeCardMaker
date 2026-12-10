using ApplicationLayer;
using CommunityToolkit.Mvvm.ComponentModel;
using Domain;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace UI;

public partial class DeckViewModel : ObservableObject, IQueryAttributable
{
    public ObservableCollection<CardViewModel> Cards { get; } = [];

    public ICommand CreateCardCommand { get; }

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _caption = string.Empty;

    private readonly DeckService _decks;
    private readonly CardService _cards;
    private readonly IDialogService _dialogs;
    private DeckId? _deckId;

    public DeckViewModel(DeckService decks, CardService cards, IDialogService dialogs)
    {
        _decks = decks;
        _cards = cards;
        _dialogs = dialogs;
        CreateCardCommand = new Command(async () => await CreateCardAsync());
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("deckId", out var value))
            throw new InvalidOperationException("deckId was not found in navigation parameters");
        if (value is not string text || !Guid.TryParse(text, out var guid))
            throw new InvalidOperationException($"Invalid deckId: {value}");
        _deckId = new DeckId(guid);
    }

    public async Task LoadAsync()
    {
        var id = _deckId ?? throw new InvalidOperationException("deckId wasn't applied before loading");
        var deck = await _decks.GetAsync(id);
        var cards = await _cards.GetByIdsAsync(deck.Cards);

        Cards.Clear();
        foreach (var card in cards)
            Cards.Add(new CardViewModel(card.Id, card.Name, card.Author, card.Rating));

        Name = deck.Name;
        Caption = DeckCaption.Build(deck.Count, deck.Style == DeckStyle.Main);
    }

    private async Task CreateCardAsync()
    {
        var id = _deckId ?? throw new InvalidOperationException("deckId wasn't applied before creating a card");
        var name = await _dialogs.PromptNameAsync("Новая карта", "Название карты");

        if (name is null)
            return;

        var card = await _cards.CreateAsync(name);

        await _decks.AddCardAsync(id, card.Id);
        await LoadAsync();
    }
}
