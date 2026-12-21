using Domain;

namespace ApplicationLayer;

public sealed record CardGroup(string Title, IReadOnlyList<ICard> Cards);