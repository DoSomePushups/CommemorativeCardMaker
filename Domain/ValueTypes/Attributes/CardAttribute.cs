namespace Domain;

public abstract record CardAttribute
{
    public abstract AttributeKind Kind { get; }
}

public abstract record CardAttribute<TValue>(TValue Value) : CardAttribute
{
    public TValue Value { get; } = Value;
}
