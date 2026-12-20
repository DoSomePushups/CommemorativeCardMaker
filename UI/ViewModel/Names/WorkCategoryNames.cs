using Domain;

namespace UI;

public static class WorkCategoryNames
{
#pragma warning disable CS8524
    public static string GetName(WorkCategory category) => category switch
    {
        WorkCategory.Other => "Другое",
        WorkCategory.Book => "Книга",
        WorkCategory.Game => "Игра",
        WorkCategory.Movie => "Фильм"
    };
#pragma warning restore CS8524
}