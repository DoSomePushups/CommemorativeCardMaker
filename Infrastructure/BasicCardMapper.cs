using Domain;

namespace Infrastructure;

internal static class BasicCardMapper
{
    public const string Kind = "basic";

    public static CardDto ToDto(BasicCard card)
        => new(card.Id.Value, Kind, card.Name, []);

    public static BasicCard ToDomain(CardDto dto)
        => dto.Kind == Kind
            ? new BasicCard(dto.Name, new CardId(dto.Id))
            : throw new NotSupportedException($"Unknown card kind: {dto.Kind}");
}