using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using Domain;

namespace UI;

public class DecksViewModel
{
    private readonly IDeckRepository _decks;

    public ObservableCollection<DeckItemViewModel> Decks { get; } = [];
    public ICommand OpenDeckCommand { get; }

    public DecksViewModel(IDeckRepository decks)
    {
        _decks = decks;
        OpenDeckCommand = new Command<DeckId>(async id => await OpenDeckAsync(id));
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
}
