using ApplicationLayer;
using Domain;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;

namespace UI;

public class DecksViewModel
{
    public ObservableCollection<DeckItemViewModel> Decks { get; } = [];
    public ICommand OpenDeckCommand { get; }
    public ICommand CreateDeckCommand { get; }
    public ICommand CreateCardCommand { get; }

    private readonly DeckService _decks;
    private readonly CardService _cards;
    private readonly IDialogService _dialogs;

    public DecksViewModel(DeckService decks, CardService cards, IDialogService dialogs)
    {
        _decks = decks;
        _cards = cards;
        _dialogs = dialogs;
        OpenDeckCommand = new Command<DeckId>(async id => await OpenDeckAsync(id));
        CreateDeckCommand = new Command(async () => await CreateDeckAsync());
        CreateCardCommand = new Command(async () => await CreateCardAsync());
    }

    public async Task LoadAsync()
    {
        var decks = await _decks.GetAllAsync();
        Decks.Clear();
        foreach (var deck in decks)
            Decks.Add(new DeckItemViewModel(deck.Id, deck.Name, deck.Count, deck.Style, deck.Style == DeckStyle.Main));
    }

    private async Task OpenDeckAsync(DeckId deckId)
    {
        Debug.WriteLine(deckId);
        await Shell.Current.GoToAsync($"{nameof(DeckPage)}?deckId={deckId.Value}");
    }

    private async Task CreateDeckAsync()
    {
        var name = await _dialogs.PromptNameAsync("Новая колода", "Название колоды");

        if (name is null)
            return;

        await _decks.CreateAsync(name);
        await LoadAsync();
    }

    private async Task CreateCardAsync()
    {
        var name = await _dialogs.PromptNameAsync("Новая карта", "Название карты");

        if (name is null)
            return;

        await _cards.CreateAsync(name);
        await LoadAsync();
    }
}
