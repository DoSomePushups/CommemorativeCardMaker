namespace Domain;

public sealed record ReviewAttribute(string Value) : CardAttribute<string>(Value)
{
    public override AttributeKind Kind => AttributeKind.Review;
}