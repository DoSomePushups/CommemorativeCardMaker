using Domain;

namespace ApplicationLayer;

public sealed class VisualizationService(DeckService decks, CardService cards)
{
    private static readonly Dictionary<VisualizationKind, ICardGroupingStrategy> Strategies =
        Enum.GetValues<VisualizationKind>()
            .ToDictionary(kind => kind, CreateStrategy);

    public static IReadOnlyList<ICardGroupingStrategy> All { get; } = [.. Strategies.Values];

    public async Task<IReadOnlyList<CardGroup>> GroupAsync(
        DeckId deckId,
        VisualizationKind kind,
        CardFilter filter,
        CancellationToken ct = default)
    {
        var deck = await decks.GetAsync(deckId, ct);
        var selected = await cards.SearchAsync(filter, deck.Cards, ct);

        return Strategies[kind].Group(selected);
    }

#pragma warning disable CS8524
    private static ICardGroupingStrategy CreateStrategy(VisualizationKind kind) => kind switch
    {
        VisualizationKind.TierList => new TierListStrategy(),
        VisualizationKind.Timeline => new TimelineStrategy()
    };
#pragma warning restore CS8524
}