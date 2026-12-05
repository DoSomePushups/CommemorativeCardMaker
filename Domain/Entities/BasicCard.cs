namespace Domain;

public class BasicCard(string name, CardId? id = null)
    : Card<BasicCard>(name, id: id)
{
    protected override BasicCard Self => this;
}