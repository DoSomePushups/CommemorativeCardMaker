namespace Domain;

public interface ICard
{
    public CardId Id { get; }
    public string Name { get; }
    public CardKind Kind { get; }
    public CardFormat Format { get; }
    public IReadOnlyDictionary<AttributeKind, CardAttribute> Attributes { get; }
    public IReadOnlySet<AttributeKind> AllowedAttributes { get; }

    public void SetName(string name);
    public void SetAttribute(CardAttribute attribute);
    public void RemoveAttribute(AttributeKind kind);
}