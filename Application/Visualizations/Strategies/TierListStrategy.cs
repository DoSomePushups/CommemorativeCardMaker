using Domain;

namespace ApplicationLayer;

public sealed class TierListStrategy : ICardGroupingStrategy
{
    private static readonly (string Title, int Min)[] Tiers =
    [
        ("S", 10),
        ("A", 8),
        ("B", 6),
        ("C", 4),
        ("D", 2),
        ("E", 1),
        ("F", 0)
    ];

    public VisualizationKind Kind => VisualizationKind.TierList;
    public string Title => "Тирлист";
    public string EmptyMessage => "Нет карточек с оценкой";

    public IReadOnlyList<CardGroup> Group(IReadOnlyList<ICard> cards)
    {
        var rated = cards
            .Select(card => (Card: card, Rating: GetRating(card)))
            .Where(pair => pair.Rating is not null)
            .Select(pair => (pair.Card, Rating: pair.Rating!.Value))
            .ToList();

        return
        [
            .. Tiers.Select(tier => new CardGroup(
                tier.Title,
                [.. rated.Where(pair => GetTier(pair.Rating) == tier.Title).Select(pair => pair.Card)]))
        ];
    }

    private static int? GetRating(ICard card)
        => card.Attributes.GetValueOrDefault(AttributeKind.Rating) is RatingAttribute rating
            ? rating.Value
            : null;

    private static string GetTier(int rating)
        => Tiers.First(tier => rating >= tier.Min).Title;
}