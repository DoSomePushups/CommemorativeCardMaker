namespace Domain;

public sealed record CardTemplate(
    string Key,
    string Title,
    CardKind Kind,
    IReadOnlySet<AttributeKind> Attributes);