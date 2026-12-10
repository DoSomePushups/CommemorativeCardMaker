using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal static class DeckMapper
{
    public static DeckDto ConvertToDto(Deck deck) => new(
        deck.Id.Value,
        deck.Name,
        deck.Style.ToString(),
        deck.IsMain,
        [.. deck.Cards.Select(id => id.Value)]);

    public static Deck ConvertToDomain(DeckDto dto) => new(
        dto.Name,
        ParseStyle(dto.Style),
        [.. dto.Cards.Select(value => new CardId(value))],
        new DeckId(dto.Id),
        dto.IsMain);

    private static DeckStyle ParseStyle(string style) =>
        Enum.TryParse<DeckStyle>(style, ignoreCase: true, out var parsed)
            ? parsed
            : DeckStyle.Default;
}