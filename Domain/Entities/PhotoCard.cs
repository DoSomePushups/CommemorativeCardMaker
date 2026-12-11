namespace Domain;

public class PhotoCard(
    string name,
    CardId? id = null,
    IEnumerable<CardAttribute>? attributes = null)
    : Card<PhotoCard>(name, attributes, id)
{
    public override CardKind Kind => CardKind.Photo;
    public override CardFormat Format => new(420, 300);

    public string? Photo => FindAttribute<PhotoAttribute>(AttributeKind.Photo)?.Value;

    protected override PhotoCard Self => this;
}