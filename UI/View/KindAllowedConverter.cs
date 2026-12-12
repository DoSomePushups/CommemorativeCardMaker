using System.Globalization;
using Domain;

namespace UI;

public sealed class KindAllowedConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is IReadOnlySet<AttributeKind> kinds
            && parameter is string text
            && Enum.TryParse<AttributeKind>(text, out var kind)
            && kinds.Contains(kind);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}