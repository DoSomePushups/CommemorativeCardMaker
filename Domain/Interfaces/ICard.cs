namespace Domain;

public interface ICard
{
    public CardId Id { get; }
    public string Name { get; }
    public CardKind Kind { get; }
    public CardFormat Format { get; }
    public IReadOnlyDictionary<AttributeKind, CardAttribute> Attributes { get; }
}