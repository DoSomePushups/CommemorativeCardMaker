using CommunityToolkit.Mvvm.ComponentModel;
using Domain;
using System.Collections.ObjectModel;
using ApplicationLayer;

namespace UI;

public partial class DeckViewModel : ObservableObject, IQueryAttributable
{
    private readonly DeckService _decks;
    private readonly CardService _cards;
    private DeckId? _deckId;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _caption = string.Empty;

    public ObservableCollection<CardViewModel> Cards { get; } = [];

    public DeckViewModel(DeckService decks, CardService cards)
    {
        _decks = decks;
        _cards = cards;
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
}
