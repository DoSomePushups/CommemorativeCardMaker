using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal static class CardMapper
{
    private const string CompletionKind = "completion";

    public static CardDto ToDto(CompletionCard card) => new(
        card.Id.Value,
        CompletionKind,
        card.Name,
        [.. card.Attributes.Values.Select(AttributeMapper.ToDto)]);

    public static CompletionCard ToDomain(CardDto dto) =>
        dto.Kind == CompletionKind
            ? new CompletionCard(dto.Name, new CardId(dto.Id), [.. dto.Attributes.Select(AttributeMapper.ToDomain)])
            : throw new NotSupportedException($"Unknown card kind: {dto.Kind}");
}