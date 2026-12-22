using Domain;

namespace UI;

internal static class DeckStyleAppearances
{
    public static IReadOnlyList<DeckStyle> Selectable { get; } =
        [.. Enum.GetValues<DeckStyle>().Where(style => Get(style).IsSelectable)];

    public static DeckStyleAppearance Get(DeckStyle style) => style switch
    {
        DeckStyle.Default => new("Без стиля", "#8D8D8D", "question.png", true),
        DeckStyle.Main => new("Главная", "#DBADFF", "sparkle.png", false),
        DeckStyle.Game => new("Игры", "#0F45A8", "gamepad.png", true),
        DeckStyle.Book => new("Книги", "#CDE3EF", "book.png", true),
        DeckStyle.Movie => new("Фильмы", "#9BC8E6", "movie.png", true),
        DeckStyle.Travel => new("Путешествия", "#81D4A7", "travel.png", true),
        DeckStyle.Birthday => new("Дни рождения", "#EAA7CB", "birthday.png", true),
        DeckStyle.Music => new("Музыка", "#A988E0", "music.png", true)
    };
}