using Domain;

namespace UI;

public static class DeckStyleNames
{
#pragma warning disable CS8524
    public static string GetName(DeckStyle style) => style switch
    {
        DeckStyle.Default => "Без стиля",
        DeckStyle.Main => "Главная",
        DeckStyle.Game => "Игры",
        DeckStyle.Book => "Книги",
        DeckStyle.Movie => "Фильмы",
        DeckStyle.Travel => "Путешествия",
        DeckStyle.Birthday => "Дни рождения",
        DeckStyle.Music => "Музыка"
    };
#pragma warning restore CS8524

}