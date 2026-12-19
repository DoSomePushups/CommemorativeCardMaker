using ApplicationLayer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Domain;

namespace UI;

public partial class CardEditViewModel : ObservableObject, IQueryAttributable
{
    private readonly CardService _cards;
    private readonly IImagePicker _images;
    private readonly IDialogService _dialogs;
    private ICard? _card;
    private CardId? _cardId;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _author = string.Empty;

    [ObservableProperty]
    private int _rating;

    [ObservableProperty]
    private WorkCategory _category;

    [ObservableProperty]
    private string _review = string.Empty;

    [ObservableProperty]
    private string _coverPath = string.Empty;

    [ObservableProperty]
    private string _photoPath = string.Empty;

    [ObservableProperty]
    private DateTime _completedOn = DateTime.Today;

    [ObservableProperty]
    private bool _hasCompletedOn;

    [ObservableProperty]
    private IReadOnlySet<AttributeKind> _allowedAttributes = new HashSet<AttributeKind>();

    public IReadOnlyList<WorkCategory> Categories { get; } = Enum.GetValues<WorkCategory>();

    public CardEditViewModel(CardService cards, IImagePicker images, IDialogService dialogs)
    {
        _cards = cards;
        _images = images;
        _dialogs = dialogs;
    }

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
        AllowedAttributes = card.AllowedAttributes;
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

        LoadDate(card);
        LoadImages(card);
    }

    [RelayCommand]
    private async Task PickCoverAsync() => CoverPath = await PickImageAsync(CoverPath);

    [RelayCommand]
    private async Task PickPhotoAsync() => PhotoPath = await PickImageAsync(PhotoPath);

    [RelayCommand]
    private async Task DeleteAsync()
    {
        var card = _card ?? throw new InvalidOperationException("Card wasn't loaded");
        if (!await _dialogs.ConfirmDeleteCardAsync(card.Name))
            return;

        await _cards.DeleteAsync(card.Id);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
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

    private void LoadImages(ICard card)
    {
        PhotoPath = GetImagePath(card, AttributeKind.Photo);
    }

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
