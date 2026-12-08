namespace Domain;

public sealed class RatingAttribute : CardAttribute<int>
{
    public override string Kind => AttributeKinds.Rating;

    public RatingAttribute(int value, AttributeId? id = null)
        : base(Validate(value), id) { }

    private static int Validate(int value) =>
        value is >= 0 and <= 10
            ? value
            : throw new ArgumentOutOfRangeException(nameof(value), "Rating must be between 0 and 10");
}