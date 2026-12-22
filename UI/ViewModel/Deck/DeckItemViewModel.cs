using Domain;

namespace UI;

public sealed record class DeckItemViewModel
{
    public DeckId Id { get; }
    public string Name { get; }
    public string Caption { get; }
    public Color Color { get; }
    public string IconSource { get; }
    public bool IsEmpty { get; }
    public bool HasTwoCards { get; }
    public bool HasMultipleCards { get; }

    public DeckItemViewModel(
        DeckId id,
        string name,
        int cardCount,
        DeckStyle style,
        bool isMain)
    {
        Id = id;
        Name = name;
        Caption = DeckCaption.Build(cardCount, isMain);
        IsEmpty = cardCount == 0;
        var appearance = DeckStyleAppearances.Get(style);

        var colorIcon = IsEmpty
            ? (Color: Color.FromArgb("#000000"), Icon: "plus.png")
            : (Color: Color.FromArgb(appearance.ColorHex), appearance.Icon);

        Color = colorIcon.Color;
        IconSource = colorIcon.Icon;

        HasTwoCards = cardCount > 1;
        HasMultipleCards = cardCount > 2;
    }
}