using Domain;

namespace UI;

internal static class Filters
{
    public static EnumFilter<WorkCategory> Categories { get; }
        = new("Все категории", WorkCategoryNames.GetName);

    public static EnumFilter<CardKind> Kinds { get; }
        = new("Все виды", CardKindNames.GetName);
}