using ApplicationLayer;

namespace UI;

public sealed class CardGroupViewModel(
    VisualizationKind kind,
    string title,
    IReadOnlyList<CardViewModel> cards)
{
    public VisualizationKind Kind { get; } = kind;
    public string Title { get; } = title;
    public IReadOnlyList<CardViewModel> Cards { get; } = cards;
}