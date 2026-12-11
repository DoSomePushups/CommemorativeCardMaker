using Domain;

namespace UI;

public abstract class CardViewModel(ICard card)
{
    public CardId Id { get; } = card.Id;
    public string Name { get; } = card.Name;
    public CardKind Kind { get; } = card.Kind;
    public int Width { get; } = card.Format.Width;
    public int Height { get; } = card.Format.Height;
}