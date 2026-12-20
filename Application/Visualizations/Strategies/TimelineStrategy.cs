using Domain;

namespace ApplicationLayer;

public sealed class TimelineStrategy : ICardGroupingStrategy
{
    public VisualizationKind Kind => VisualizationKind.Timeline;
    public string Title => "Временная линия";
    public string EmptyMessage => "Нет карточек с датой завершения";

    public IReadOnlyList<CardGroup> Group(IReadOnlyList<ICard> cards)
    {
        var dated = cards
            .Select(card => (Card: card, Date: GetDate(card)))
            .Where(pair => pair.Date is not null)
            .Select(pair => (pair.Card, Date: pair.Date!.Value))
            .OrderBy(pair => pair.Date)
            .ToList();

        return
        [
            .. dated
                .GroupBy(pair => pair.Date.Year)
                .Select(group => new CardGroup(
                    group.Key.ToString(),
                    [.. group.Select(pair => pair.Card)]))
        ];
    }

    private static DateOnly? GetDate(ICard card)
        => card.Attributes.GetValueOrDefault(AttributeKind.CompletionDate) is CompletionDateAttribute date
            ? date.Value
            : null;
}