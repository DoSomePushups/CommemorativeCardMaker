namespace Domain;

public sealed record CompletionDateAttribute(DateOnly Value) : CardAttribute<DateOnly>(Value)
{
    public override AttributeKind Kind => AttributeKind.CompletionDate;
}