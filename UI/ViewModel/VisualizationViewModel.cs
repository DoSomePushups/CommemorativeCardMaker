using ApplicationLayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;
using System.Collections.ObjectModel;

namespace UI;

public partial class VisualizationViewModel(
    DeckService decks,
    VisualizationService visualizations,
    IDialogService dialogs) : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    public partial string DeckName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string VisualizationTitle { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string CategoryTitle { get; set; } = Filters.Categories.Options[0];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasGroups))]
    public partial bool IsEmpty { get; set; }

    [ObservableProperty]
    public partial string EmptyMessage { get; set; } = string.Empty;
    public ObservableCollection<CardGroupViewModel> Groups { get; } = [];

    public bool HasGroups => !IsEmpty;

    private DeckId? _deckId;
    private int _categoryIndex;
    private ICardGroupingStrategy _strategy = VisualizationService.All[0];

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("deckId", out var value)
            && value is string text
            && Guid.TryParse(text, out var guid))
            _deckId = new DeckId(guid);
        else
            throw new InvalidOperationException("Invalid deckId in navigation parameters");
    }

    public async Task LoadAsync()
    {
        var deck = await decks.GetAsync(GetDeckId());
        var filter = new CardFilter(Category: EnumFilter<WorkCategory>.GetValue(_categoryIndex));
        var groups = await visualizations.GroupAsync(deck.Id, _strategy.Kind, filter);

        Groups.Clear();

        foreach (var group in groups)
            Groups.Add(new CardGroupViewModel(
                _strategy.Kind,
                group.Title,
                [.. group.Cards.Select(CardViewModelFactory.Create)]));

        DeckName = deck.Name;
        VisualizationTitle = _strategy.Title;
        EmptyMessage = _strategy.EmptyMessage;
        IsEmpty = Groups.All(group => group.Cards.Count == 0);
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task PickVisualizationAsync()
    {
        var index = await dialogs.PromptOptionAsync(
            "Визуализация",
            [.. VisualizationService.All.Select(strategy => strategy.Title)]);

        if (index < 0)
            return;

        _strategy = VisualizationService.All[index];
        await LoadAsync();
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task PickCategoryAsync()
    {
        var index = await dialogs.PromptOptionAsync("Категория", Filters.Categories.Options);

        if (index < 0)
            return;

        _categoryIndex = index;
        CategoryTitle = Filters.Categories.Options[index];
        await LoadAsync();
    }

    private DeckId GetDeckId()
        => _deckId ?? throw new InvalidOperationException("deckId wasn't applied before loading");
}