namespace Domain;

public class PhotoCard(
    string name,
    CardId? id = null,
    IEnumerable<CardAttribute>? attributes = null,
    DateOnly createdAt = default)
    : Card<PhotoCard>(name, attributes, id, createdAt)
{
    public string? Photo => FindAttribute<PhotoAttribute>(AttributeKind.Photo)?.Value;

    public override CardKind Kind => CardKind.Photo;
    public override CardFormat Format => new(480, 370);
    public override IReadOnlySet<AttributeKind> AllowedAttributes { get; } = new HashSet<AttributeKind>
    {
        AttributeKind.Photo
    };

    protected override PhotoCard Self => this;
}