using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal static class CardMapper
{
    private const string CompletionKind = "completion";

    public static CardDto ConvertToDto(CompletionCard card) => new(
        card.Id.Value,
        CompletionKind,
        card.Name,
        [.. card.Attributes.Values.Select(AttributeMapper.ConvertToDto)]);

    public static CompletionCard ConvertToDomain(CardDto dto) =>
        dto.Kind == CompletionKind
            ? new CompletionCard(dto.Name, new CardId(dto.Id), [.. dto.Attributes.Select(AttributeMapper.ConvertToDomain)])
            : throw new NotSupportedException($"Unknown card kind: {dto.Kind}");
}