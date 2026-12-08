namespace Domain;

public class CompletionCard(
    string name,
    CardId? id = null,
    IEnumerable<CardAttribute>? attributes = null)
    : Card<CompletionCard>(name, attributes, id)
{
    public string? Author => FindAttribute<AuthorAttribute>(AttributeKind.Author)?.Value;
    public int? Rating => FindAttribute<RatingAttribute>(AttributeKind.Rating)?.Value;
    public WorkCategory? Category => FindAttribute<CategoryAttribute>(AttributeKind.Category)?.Value;

    protected override CompletionCard Self => this;
}