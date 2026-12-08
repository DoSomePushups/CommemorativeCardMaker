namespace Domain;

public sealed record AuthorAttribute(string Value) : CardAttribute<string>(Value)
{
    public override AttributeKind Kind => AttributeKind.Author;
}