using Domain;

namespace UI;

public class DeckItemViewModel
{
    public DeckId Id { get; set; }
    public string Name { get; set; }
    public string Caption { get; set; }
    public Color Color { get; set; }
    public string IconSource { get; set; }
    public bool IsEmpty { get; set; }
    public bool HasTwoCards { get; set; }
    public bool HasMultipleCards { get; set; }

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