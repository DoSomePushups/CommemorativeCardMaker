namespace Domain;

public sealed class CategoryAttribute(WorkCategory value, AttributeId? id = null)
    : CardAttribute<WorkCategory>(value, id)
{
    public override string Kind => AttributeKinds.Category;
}