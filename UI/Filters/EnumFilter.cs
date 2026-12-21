namespace UI;

internal sealed class EnumFilter<TEnum>(string allLabel, Func<TEnum, string> getTitle)
    where TEnum : struct, Enum
{
    private static readonly TEnum[] Values = Enum.GetValues<TEnum>();

    public IReadOnlyList<string> Options { get; } = [allLabel, .. Values.Select(getTitle)];

    public static TEnum? GetValue(int index) => index == 0 ? null : Values[index - 1];
}