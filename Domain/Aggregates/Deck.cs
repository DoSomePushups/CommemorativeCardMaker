namespace Domain;

public class Deck(
    string name,
    DeckStyle style = DeckStyle.Default,
    HashSet<CardId>? cards = null,
    DeckId? id = null,
    bool isMain = false)
    : Entity<DeckId>(id ?? new(Guid.NewGuid()))
{
    private readonly HashSet<CardId> _cards = [.. cards ?? []];
    public IReadOnlySet<CardId> Cards => _cards;

    public string Name { get; private set; } = ValidationService.ValidateName(name);

    private DeckStyle _style = style;
    public DeckStyle Style => _style;

    public void ChangeStyle(DeckStyle style) => _style = style;

    public int Count => _cards.Count;

    public bool IsEmpty => Count == 0;

    public bool IsMain { get; } = isMain;

    public Deck AddCard(CardId id)
    {
        _cards.Add(id);
        return this;
    }

    public Deck AddCards(IEnumerable<CardId> ids)
    {
        foreach (var id in ids)
            _cards.Add(id);
        return this;
    }

    public Deck RemoveCard(CardId id)
    {
        _cards.Remove(id);
        return this;
    }
}
