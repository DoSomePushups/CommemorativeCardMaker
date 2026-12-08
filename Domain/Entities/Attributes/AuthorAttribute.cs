namespace Domain;

public sealed class AuthorAttribute(string value, AttributeId? id = null)
    : CardAttribute<string>(value, id)
{
    public override string Kind => AttributeKinds.Author;
}