using ApplicationLayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;
using System.Collections.ObjectModel;

namespace UI;

public partial class DecksViewModel(DeckService decks, CardService cards, IDialogService dialogs)
    : ObservableObject
{
    public ObservableCollection<DeckItemViewModel> Decks { get; } = [];

    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    private readonly SearchDelayer _searchDelayer = new();

    partial void OnSearchTextChanged(string value)
        => _ = ErrorHandling.RunAsync(() => _searchDelayer.RunAsync(LoadAsync));

    public async Task LoadAsync()
    {
        var all = await decks.GetAllAsync();

        SyncDecks([.. all
            .Where(deck => deck.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(deck => deck.Count)
            .ThenBy(deck => deck.Name)
            .Select(CreateItem)]);
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task OpenDeckAsync(DeckId deckId)
        => await Shell.Current.GoToAsync($"{nameof(DeckPage)}?deckId={deckId.Value}");

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task CreateDeckAsync()
    {
        var name = await dialogs.PromptDeckNameAsync();

        if (name is null)
            return;

        var style = await dialogs.PromptDeckStyleAsync();

        if (style is null)
            return;

        await decks.CreateAsync(name, style.Value);
        await LoadAsync();
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task CreateCardAsync()
    {
        var name = await dialogs.PromptCardNameAsync();

        if (name is null)
            return;

        var kind = await dialogs.PromptCardKindAsync();
        if (kind is null)
            return;

        await cards.CreateAsync(name, kind.Value);
        await LoadAsync();
    }

    private static DeckItemViewModel CreateItem(Deck deck)
        => new(deck.Id, deck.Name, deck.Count, deck.Style, deck.IsMain);

    private void SyncDecks(IReadOnlyList<DeckItemViewModel> ordered)
    {
        for (var index = 0; index < ordered.Count; index++)
            SyncAt(index, ordered[index]);

        while (Decks.Count > ordered.Count)
            Decks.RemoveAt(Decks.Count - 1);
    }

    private void SyncAt(int index, DeckItemViewModel expected)
    {
        var current = GetIndexOf(expected.Id);

        if (current < 0)
        {
            Decks.Insert(index, expected);
            return;
        }

        if (current != index)
            Decks.Move(current, index);

        if (!Decks[index].Equals(expected))
            Decks[index] = expected;
    }

    private int GetIndexOf(DeckId id)
    {
        for (var index = 0; index < Decks.Count; index++)
        {
            if (Decks[index].Id == id)
                return index;
        }

        return -1;
    }
}
