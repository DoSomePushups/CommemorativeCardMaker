using Domain;

namespace UI;

internal static class CategoryFilter
{
    public static IReadOnlyList<string> Options { get; }
        = ["Все категории", .. Enum.GetValues<WorkCategory>().Select(WorkCategoryNames.GetName)];

    public static WorkCategory? GetCategory(int index)
        => index == 0 ? null : Enum.GetValues<WorkCategory>()[index - 1];
}