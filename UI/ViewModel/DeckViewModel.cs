using System.Collections.ObjectModel;
using ApplicationLayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;

namespace UI;

public partial class DeckViewModel(DeckService decks, CardService cards, IDialogService dialogs)
    : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _caption = string.Empty;

    public ObservableCollection<CardViewModel> Cards { get; } = [];

    private DeckId? _deckId;
    private bool _isMain;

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
        var deck = await decks.GetAsync(GetDeckId());
        var deckCards = await cards.GetByIdsAsync(deck.Cards);

        _isMain = deck.IsMain;
        Cards.Clear();

        foreach (var card in deckCards)
            Cards.Add(CardViewModelFactory.Create(card));

        Name = deck.Name;
        Caption = DeckCaption.Build(Cards.Count, _isMain);
    }

    [RelayCommand]
    private async Task CreateCardAsync()
    {
        var name = await dialogs.PromptCardNameAsync();

        if (name is null)
            return;

        var kind = await dialogs.PromptCardKindAsync();
        if (kind is null)
            return;

        var card = await cards.CreateAsync(name, kind.Value, GetDeckId());

        Cards.Add(CardViewModelFactory.Create(card));
        Caption = DeckCaption.Build(Cards.Count, _isMain);
    }

    [RelayCommand]
    private async Task OpenCardAsync(CardId cardId)
        => await Shell.Current.GoToAsync($"{nameof(CardEditPage)}?cardId={cardId.Value}");

    private DeckId GetDeckId()
        => _deckId ?? throw new InvalidOperationException("deckId wasn't applied before loading");
}
