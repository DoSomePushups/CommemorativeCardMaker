namespace Domain;

public sealed record CategoryAttribute(WorkCategory Value) : CardAttribute<WorkCategory>(Value)
{
    public override AttributeKind Kind => AttributeKind.Category;
}