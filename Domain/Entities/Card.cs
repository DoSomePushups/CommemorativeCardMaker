namespace Domain;

public abstract class Card<TCard>(
    string name,
    IEnumerable<CardAttribute>? attributes = null,
    CardId? id = null)
    : Entity<CardId>(id ?? new(Guid.NewGuid())), ICard
    where TCard : Card<TCard>
{
    private readonly Dictionary<AttributeKind, CardAttribute> _attributes =
        attributes?.ToDictionary(attribute => attribute.Kind) ?? [];
    public IReadOnlyDictionary<AttributeKind, CardAttribute> Attributes => _attributes;

    public string Name { get; private set; } = ValidationService.ValidateName(name);

    public abstract CardKind Kind { get; }
    public abstract CardFormat Format { get; }

    protected abstract TCard Self { get; }

    public TCard ChangeName(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
        return Self;
    }

    public TCard AddAttribute(CardAttribute attribute)
    {
        _attributes[attribute.Kind] = attribute;
        return Self;
    }

    public TCard AddAttributes(IEnumerable<CardAttribute> attributes)
    {
        foreach (var attribute in attributes)
            _attributes[attribute.Kind] = attribute;
        return Self;
    }

    public TCard RemoveAttribute(AttributeKind kind)
    {
        _attributes.Remove(kind);
        return Self;
    }

    protected TAttribute? FindAttribute<TAttribute>(AttributeKind kind)
        where TAttribute : CardAttribute
        => _attributes.TryGetValue(kind, out var attribute) ? attribute as TAttribute : null;
}