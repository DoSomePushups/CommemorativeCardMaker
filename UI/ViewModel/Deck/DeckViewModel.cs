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
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Caption { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsFilterVisible { get; set; }

    [ObservableProperty]
    public partial int KindFilterIndex { get; set; }

    [ObservableProperty]
    public partial int CategoryFilterIndex { get; set; }

    [ObservableProperty]
    public partial int MinRating { get; set; }

    public static IReadOnlyList<string> KindOptions => Filters.Kinds.Options;

    public static IReadOnlyList<string> CategoryOptions => Filters.Categories.Options;

    private readonly SearchDelayer _searchDelayer = new();

    partial void OnSearchTextChanged(string value) 
        => _ = ErrorHandling.RunAsync(() => _searchDelayer.RunAsync(LoadAsync));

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
        var deckCards = await cards.SearchAsync(BuildFilter(), deck.Cards);

        _isMain = deck.IsMain;
        Cards.Clear();

        foreach (var card in deckCards)
            Cards.Add(CardViewModelFactory.Create(card));

        Name = deck.Name;
        Caption = DeckCaption.Build(deck.Count, _isMain);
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

        var card = await cards.CreateAsync(name, kind.Value, GetDeckId());

        Cards.Add(CardViewModelFactory.Create(card));
        Caption = DeckCaption.Build(Cards.Count, _isMain);
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task OpenCardAsync(CardId cardId)
        => await Shell.Current.GoToAsync($"{nameof(CardEditPage)}?cardId={cardId.Value}");

    [RelayCommand]
    private void ToggleFilter() => IsFilterVisible = !IsFilterVisible;

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task ApplyFilterAsync()
    {
        IsFilterVisible = false;
        await LoadAsync();
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task ResetFilterAsync()
    {
        KindFilterIndex = 0;
        CategoryFilterIndex = 0;
        MinRating = 0;
        await LoadAsync();
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task OpenVisualizationAsync()
        => await Shell.Current.GoToAsync($"{nameof(VisualizationPage)}?deckId={GetDeckId().Value}");

    private DeckId GetDeckId()
        => _deckId ?? throw new InvalidOperationException("deckId wasn't applied before loading");

    private CardFilter BuildFilter() => new(
        Text: SearchText,
        Kind: EnumFilter<CardKind>.GetValue(KindFilterIndex),
        Category: EnumFilter<WorkCategory>.GetValue(CategoryFilterIndex),
        MinRating: MinRating == 0 ? null : MinRating);
}
