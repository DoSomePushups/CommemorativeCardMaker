namespace Domain;

public sealed record RatingAttribute : CardAttribute<int>
{
    public override AttributeKind Kind => AttributeKind.Rating;

    public RatingAttribute(int value) : base(Validate(value)) { }

    private static int Validate(int value) =>
        value is >= 0 and <= 10
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Rating must be between 0 and 10");
}