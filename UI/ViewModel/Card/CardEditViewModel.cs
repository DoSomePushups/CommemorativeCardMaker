using ApplicationLayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;

namespace UI;

public partial class CardEditViewModel(
    CardService cards,
    IImagePicker images,
    IDialogService dialogs)
    : ObservableObject, IQueryAttributable
{
    public string TemplateTitle => SelectedTemplate?.Title ?? "Все поля";

    private readonly CardService _cards = cards;
    private readonly IImagePicker _images = images;
    private readonly IDialogService _dialogs = dialogs;
    private ICard? _card;
    private CardId? _cardId;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Author { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int Rating { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CategoryTitle))]
    public partial WorkCategory Category { get; set; }

    public string CategoryTitle => WorkCategoryNames.GetName(Category);

    [ObservableProperty]
    public partial string Review { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PhotoPath { get; set; } = string.Empty;

    [ObservableProperty]
    public partial DateTime CompletedOn { get; set; } = DateTime.Today;

    [ObservableProperty]
    public partial bool HasCompletedOn { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<CardTemplate> Templates { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemplateTitle))]
    public partial CardTemplate? SelectedTemplate { get; set; }

    [ObservableProperty]
    public partial IReadOnlySet<AttributeKind> VisibleAttributes { get; set; } = new HashSet<AttributeKind>();

    [ObservableProperty]
    public partial IReadOnlyList<string> AuthorSuggestions { get; set; } = [];

    private IReadOnlyList<string> _knownAuthors = [];

    partial void OnAuthorChanged(string value) => UpdateAuthorSuggestions();

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("cardId", out var value)
            && value is string text
            && Guid.TryParse(text, out var guid))
            _cardId = new CardId(guid);
        else
            throw new InvalidOperationException("Invalid cardId in navigation parameters");
    }

    public async Task LoadAsync()
    {
        var card = await _cards.GetAsync(GetCardId());

        _card = card;
        VisibleAttributes = card.AllowedAttributes;
        Name = card.Name;

        Author = card.Attributes.GetValueOrDefault(AttributeKind.Author) is AuthorAttribute author
            ? author.Value
            : string.Empty;
        Review = card.Attributes.GetValueOrDefault(AttributeKind.Review) is ReviewAttribute review
            ? review.Value
            : string.Empty;
        Rating = card.Attributes.GetValueOrDefault(AttributeKind.Rating) is RatingAttribute rating
            ? rating.Value
            : 0;
        Category = card.Attributes.GetValueOrDefault(AttributeKind.Category) is CategoryAttribute category
            ? category.Value
            : WorkCategory.Other;
        Templates =
            [
            CardTemplates.CreateFull(card),
            .. CardTemplates.GetForKind(card.Kind)
            ];
        SelectedTemplate = Templates[0];

        LoadDate(card);
        LoadImages(card);

        _knownAuthors = await _cards.GetKnownValuesAsync(AttributeKind.Author);
        UpdateAuthorSuggestions();
    }

    partial void OnSelectedTemplateChanged(CardTemplate? value) => UpdateVisibleAttributes();

    private void UpdateAuthorSuggestions()
    {
        AuthorSuggestions = string.IsNullOrWhiteSpace(Author)
            ? []
            : [.. _knownAuthors
            .Where(name => name != Author && name.Contains(Author, StringComparison.OrdinalIgnoreCase))
            .Take(5)];
    }

    [RelayCommand]
    private void ApplyAuthorSuggestion(string name) => Author = name;

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task PickCategoryAsync()
    {
        var category = await _dialogs.PromptCategoryAsync();

        if (category is not null)
            Category = category.Value;
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task PickTemplateAsync()
    {
        var template = await _dialogs.PromptTemplateAsync(Templates);

        if (template is not null)
            SelectedTemplate = template;
    }

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private async Task PickPhotoAsync() => PhotoPath = await PickImageAsync(PhotoPath);

    [RelayCommand(FlowExceptionsToTaskScheduler = true)]
    private Task DeleteAsync() => ErrorHandling.RunAsync(DeleteAsyncBody);

    private async Task DeleteAsyncBody()
    {
        var card = _card ?? throw new InvalidOperationException("Card wasn't loaded");
        if (!await _dialogs.ConfirmDeleteCardAsync(card.Name))
            return;

        await _cards.DeleteAsync(card.Id);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand(CanExecute = nameof(CanSave), FlowExceptionsToTaskScheduler = true)]
    private Task SaveAsync() => ErrorHandling.RunAsync(SaveAsyncBody);

    private async Task SaveAsyncBody()
    {
        var card = _card ?? throw new InvalidOperationException("Card wasn't loaded");

        card.SetName(Name);
        ApplyText(card, AttributeKind.Author, Author, value => new AuthorAttribute(value));
        ApplyText(card, AttributeKind.Review, Review, value => new ReviewAttribute(value));
        ApplyRating(card, Rating);
        ApplyCategory(card, Category);
        ApplyDate(card);
        ApplyImage(card, AttributeKind.Photo, PhotoPath, value => new PhotoAttribute(value));

        await _cards.SaveAsync(card);
        await Shell.Current.GoToAsync("..");
    }

    private void UpdateVisibleAttributes()
    {
        if (_card is null || SelectedTemplate is null)
            return;

        VisibleAttributes = new HashSet<AttributeKind>(
            _card.AllowedAttributes.Intersect(SelectedTemplate.Attributes));
    }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Name);

    private CardId GetCardId()
        => _cardId ?? throw new InvalidOperationException("cardId wasn't applied before loading");

    private void LoadDate(ICard card)
    {
        var date = card.Attributes.GetValueOrDefault(AttributeKind.CompletionDate)
            as CompletionDateAttribute;

        HasCompletedOn = date is not null;
        CompletedOn = (date?.Value ?? card.CreatedAt).ToDateTime(TimeOnly.MinValue);
    }

    private void LoadImages(ICard card) => PhotoPath = GetImagePath(card, AttributeKind.Photo);

    private async Task<string> PickImageAsync(string current)
    {
        var fileName = await _images.PickAsync();
        return fileName is null ? current : PhotoFile.GetPath(fileName);
    }

    private static string GetImagePath(ICard card, AttributeKind kind)
        => card.Attributes.GetValueOrDefault(kind) is CardAttribute<string> attribute
            ? PhotoFile.GetPath(attribute.Value)
            : string.Empty;

    private static void ApplyText(
        ICard card,
        AttributeKind kind,
        string text,
        Func<string, CardAttribute> create)
    {
        if (!card.AllowedAttributes.Contains(kind))
            return;

        if (string.IsNullOrWhiteSpace(text))
        {
            card.RemoveAttribute(kind);
            return;
        }

        card.SetAttribute(create(text.Trim()));
    }

    private static void ApplyRating(ICard card, int rating)
    {
        if (!card.AllowedAttributes.Contains(AttributeKind.Rating))
            return;

        if (rating == 0)
        {
            card.RemoveAttribute(AttributeKind.Rating);
            return;
        }

        card.SetAttribute(new RatingAttribute(rating));
    }

    private static void ApplyCategory(ICard card, WorkCategory category)
    {
        if (card.AllowedAttributes.Contains(AttributeKind.Category))
            card.SetAttribute(new CategoryAttribute(category));
    }

    private void ApplyDate(ICard card)
    {
        if (!card.AllowedAttributes.Contains(AttributeKind.CompletionDate))
            return;

        if (!HasCompletedOn)
        {
            card.RemoveAttribute(AttributeKind.CompletionDate);
            return;
        }

        card.SetAttribute(new CompletionDateAttribute(DateOnly.FromDateTime(CompletedOn)));
    }

    private static void ApplyImage(
        ICard card,
        AttributeKind kind,
        string path,
        Func<string, CardAttribute> create)
    {
        if (!card.AllowedAttributes.Contains(kind))
            return;

        if (string.IsNullOrWhiteSpace(path))
        {
            card.RemoveAttribute(kind);
            return;
        }

        card.SetAttribute(create(Path.GetFileName(path)));
    }
}
