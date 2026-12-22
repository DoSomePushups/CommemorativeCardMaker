using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal static class DeckMapper
{
    public static DeckDto ConvertToDto(Deck deck)
        => MappingGuard.Run(
            $"deck with id {deck.Id} and name {deck.Name}",
            () => new DeckDto(
                deck.Id.Value,
                deck.Name,
                deck.Style.ToString(),
                deck.IsMain,
                [.. deck.Cards.Select(id => id.Value)]));

    public static Deck ConvertToDomain(DeckDto dto)
        => MappingGuard.Run(
            $"deck dto with id {dto.Id} and name {dto.Name}",
            () => new Deck(
                dto.Name,
                ParseStyle(dto.Style),
                [.. dto.Cards.Select(value => new CardId(value))],
                new DeckId(dto.Id),
                dto.IsMain));

    private static DeckStyle ParseStyle(string style) =>
        Enum.TryParse<DeckStyle>(style, ignoreCase: true, out var parsed)
            ? parsed
            : DeckStyle.Default;
}