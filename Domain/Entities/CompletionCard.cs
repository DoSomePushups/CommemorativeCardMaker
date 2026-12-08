namespace Domain;

public class CompletionCard(
    string name,
    CardId? id = null,
    IEnumerable<CardAttribute>? attributes = null)
    : Card<CompletionCard>(name, attributes, id)
{
    public string? Author => FindAttribute<AuthorAttribute>(AttributeKinds.Author)?.Value;
    public int? Rating => FindAttribute<RatingAttribute>(AttributeKinds.Rating)?.Value;
    public WorkCategory? Category => FindAttribute<CategoryAttribute>(AttributeKinds.Category)?.Value;

    protected override CompletionCard Self => this;
}