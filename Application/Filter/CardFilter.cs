using Domain;

namespace ApplicationLayer;

public sealed record CardFilter(
    string? Text = null,
    CardKind? Kind = null,
    WorkCategory? Category = null,
    int? MinRating = null)
{
    public static CardFilter Empty { get; } = new();
}