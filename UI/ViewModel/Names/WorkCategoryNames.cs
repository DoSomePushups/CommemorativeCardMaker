using Domain;

namespace UI;

public static class WorkCategoryNames
{
    public static string GetName(WorkCategory category) => category switch
    {
        WorkCategory.Other => "Другое",
        WorkCategory.Book => "Книга",
        WorkCategory.Game => "Игра",
        WorkCategory.Movie => "Фильм"
    };
}