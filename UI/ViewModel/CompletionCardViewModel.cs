using Domain;

namespace UI;

public sealed class CompletionCardViewModel(CompletionCard card) : CardViewModel(card)
{
    public string Author { get; } = card.Author ?? string.Empty;
    public string Rating { get; } = card.Rating is { } rating ? $"★ {rating}" : string.Empty;
    public bool HasAuthor { get; } = card.Author is not null;
    public bool HasRating { get; } = card.Rating is not null;
}