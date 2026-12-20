using Domain;

namespace ApplicationLayer;

internal static class CardFilterMatcher
{
    public static bool Matches(ICard card, CardFilter filter)
        => MatchesText(card, filter.Text)
        && MatchesKind(card, filter.Kind)
        && MatchesCategory(card, filter.Category)
        && MatchesRating(card, filter.MinRating);

    private static bool MatchesText(ICard card, string? text)
        => string.IsNullOrWhiteSpace(text)
        || card.Name.Contains(text, StringComparison.OrdinalIgnoreCase);

    private static bool MatchesKind(ICard card, CardKind? kind)
        => kind is null || card.Kind == kind;

    private static bool MatchesCategory(ICard card, WorkCategory? category)
        => category is null
        || (card.Attributes.GetValueOrDefault(AttributeKind.Category) is CategoryAttribute attribute
            && attribute.Value == category);

    private static bool MatchesRating(ICard card, int? minRating)
        => minRating is null
        || (card.Attributes.GetValueOrDefault(AttributeKind.Rating) is RatingAttribute attribute
            && attribute.Value >= minRating);
}