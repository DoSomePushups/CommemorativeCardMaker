using Domain;

namespace UI;

public static class CardKindNames
{
    public static string GetName(CardKind kind) => kind switch
    {
        CardKind.Completion => "Обычная карточка",
        CardKind.Photo => "Фотокарточка"
    };

    public static string GetKind(CardKind kind) => kind switch
    {
        CardKind.Completion => "Обычная карточка",
        CardKind.Photo => "Фотокарточка"
    };
}