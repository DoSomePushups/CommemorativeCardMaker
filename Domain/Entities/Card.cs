namespace Domain;

public abstract class Card<TCard> : Entity<CardId>, ICard
    where TCard : Card<TCard>
{
    private readonly Dictionary<AttributeKind, CardAttribute> _attributes;
    public IReadOnlyDictionary<AttributeKind, CardAttribute> Attributes => _attributes;

    public DateOnly CreatedAt { get; }
    public string Name { get; private set; }

    public abstract CardKind Kind { get; }
    public abstract CardFormat Format { get; }
    public abstract IReadOnlySet<AttributeKind> AllowedAttributes { get; }

    protected abstract TCard Self { get; }

    protected Card(
        string name,
        IEnumerable<CardAttribute>? attributes = null,
        CardId? id = null,
        DateOnly createdAt = default)
        : base(id ?? new(Guid.NewGuid()))
    {
        Name = ValidationService.ValidateName(name);
        CreatedAt = createdAt == default ? DateOnly.FromDateTime(DateTime.Today) : createdAt;
        _attributes = [];
        AddAttributes(attributes ?? []);
    }

    public TCard ChangeName(string name)
    {
        Name = ValidationService.ValidateName(name);
        return Self;
    }

    public TCard AddAttribute(CardAttribute attribute)
    {
        if (!AllowedAttributes.Contains(attribute.Kind))
            throw new InvalidOperationException($"{Kind} can't hold {attribute.Kind}");

        _attributes[attribute.Kind] = attribute;
        return Self;
    }

    public TCard AddAttributes(IEnumerable<CardAttribute> attributes)
    {
        foreach (var attribute in attributes)
            AddAttribute(attribute);
        return Self;
    }

    public TCard RemoveAttribute(AttributeKind kind)
    {
        _attributes.Remove(kind);
        return Self;
    }

    void ICard.SetName(string name) => ChangeName(name);

    void ICard.SetAttribute(CardAttribute attribute) => AddAttribute(attribute);

    void ICard.RemoveAttribute(AttributeKind kind) => RemoveAttribute(kind);

    protected TAttribute? FindAttribute<TAttribute>(AttributeKind kind)
        where TAttribute : CardAttribute
        => _attributes.TryGetValue(kind, out var attribute) ? attribute as TAttribute : null;
}