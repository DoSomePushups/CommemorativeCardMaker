using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal static class CardMapper
{
    private const string BasicKind = "basic";

    public static CardDto ToDto(BasicCard card) => new(
        card.Id.Value,
        BasicKind,
        card.Name,
        []);

    public static BasicCard ToDomain(CardDto dto) =>
        dto.Kind == BasicKind
            ? new BasicCard(dto.Name, new CardId(dto.Id))
            : throw new NotSupportedException($"Unknown card kind: {dto.Kind}");
}