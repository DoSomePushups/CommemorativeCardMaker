using Domain;

namespace UI;

public sealed class CompletionCardViewModel(CompletionCard card) : CardViewModel(card)
{
    public string PhotoSource { get; } = PhotoFile.GetPath(card.Photo);
    public bool HasPhoto { get; } = File.Exists(PhotoFile.GetPath(card.Photo));
    public bool ShowPlaceholder => !HasPhoto;
    public string Author => card.Author ?? string.Empty;
    public string Rating => card.Rating is { } rating ? $"★ {rating}" : string.Empty;
    public bool HasAuthor => card.Author is not null;
    public bool HasRating => card.Rating is not null;
}