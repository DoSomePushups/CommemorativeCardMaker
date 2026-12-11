namespace Domain;

public sealed record PhotoAttribute(string Value) : CardAttribute<string>(Value)
{
    public override AttributeKind Kind => AttributeKind.Photo;
}