using Domain;

namespace UI;

public static class CardKindNames
{
#pragma warning disable CS8524
    public static string GetName(CardKind kind) => kind switch
    {
        CardKind.Completion => "Обычная карточка",
        CardKind.Photo => "Фотокарточка"
    };
#pragma warning restore CS8524

    public static string GetKind(CardKind kind) => kind switch
    {
        CardKind.Completion => "Обычная карточка",
        CardKind.Photo => "Фотокарточка"
    };
}