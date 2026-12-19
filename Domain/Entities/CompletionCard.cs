namespace Domain;

public class CompletionCard(
    string name,
    CardId? id = null,
    IEnumerable<CardAttribute>? attributes = null,
    DateOnly createdAt = default)
    : Card<CompletionCard>(name, attributes, id, createdAt)
{
    public string? Author => FindAttribute<AuthorAttribute>(AttributeKind.Author)?.Value;
    public int? Rating => FindAttribute<RatingAttribute>(AttributeKind.Rating)?.Value;
    public WorkCategory? Category => FindAttribute<CategoryAttribute>(AttributeKind.Category)?.Value;
    public string? Review => FindAttribute<ReviewAttribute>(AttributeKind.Review)?.Value;
    public string? Photo => FindAttribute<PhotoAttribute>(AttributeKind.Photo)?.Value;
    public DateOnly? CompletedOn => FindAttribute<CompletionDateAttribute>(AttributeKind.CompletionDate)?.Value;

    public override CardKind Kind => CardKind.Completion;
    public override CardFormat Format => new(300, 420);
    public override IReadOnlySet<AttributeKind> AllowedAttributes { get; } = new HashSet<AttributeKind>
    {
        AttributeKind.Author,
        AttributeKind.Rating,
        AttributeKind.Category,
        AttributeKind.Review,
        AttributeKind.Photo,
        AttributeKind.CompletionDate
    };

    protected override CompletionCard Self => this;
}