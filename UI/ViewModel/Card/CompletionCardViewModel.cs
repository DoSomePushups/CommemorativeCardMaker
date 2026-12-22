using Domain;

namespace UI;

public sealed class CompletionCardViewModel(CompletionCard card) : CardViewModel(card)
{
    public string Author => card.Author ?? string.Empty;
    public string Rating => card.Rating is { } rating ? $"★ {rating}" : string.Empty;
    public bool HasAuthor => card.Author is not null;
    public bool HasRating => card.Rating is not null;
    public string Review => card.Review ?? string.Empty;
    public bool HasReview => card.Review is not null;
}