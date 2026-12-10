using Domain;

namespace UI;

public class DeckItemViewModel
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

        var colorIcon = IsEmpty
            ? (Color: Color.FromArgb("#000000"), Icon: "plus.png")
            : GetMatchingColorIcon(style);

        Color = colorIcon.Color;
        IconSource = colorIcon.Icon;

        HasTwoCards = cardCount > 1;
        HasMultipleCards = cardCount > 2;
    }

    private static (Color Color, string Icon) GetMatchingColorIcon(
        DeckStyle style) => style switch
        {
            DeckStyle.Main =>
            (Color.FromArgb("#DBADFF"), "sparkle.png"),

            DeckStyle.Game =>
            (Color.FromArgb("#0F45A8"), "gamepad.png"),

            _ =>
            (Color.FromArgb("#8D8D8D"), "question.png")
        };
}