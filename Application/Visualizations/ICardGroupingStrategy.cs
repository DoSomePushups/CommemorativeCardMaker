using Domain;

namespace ApplicationLayer;

public interface ICardGroupingStrategy
{
    public VisualizationKind Kind { get; }
    public string Title { get; }
    public string EmptyMessage { get; }

    public IReadOnlyList<CardGroup> Group(IReadOnlyList<ICard> cards);
}