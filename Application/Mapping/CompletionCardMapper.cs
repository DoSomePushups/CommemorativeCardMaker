using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal sealed class CompletionCardMapper : ICardKindMapper
{
    public CardKind Kind => CardKind.Completion;

    public CardDto ConvertToDto(ICard card) => new(
        card.Id.Value,
        CardKind.Completion.ToString(),
        card.Name,
        [.. card.Attributes.Values.Select(AttributeMapper.ConvertToDto)],
        card.CreatedAt);

    public ICard ConvertToDomain(CardDto dto) => new CompletionCard(
        dto.Name,
        new CardId(dto.Id),
        [.. dto.Attributes.Select(AttributeMapper.ConvertToDomain)],
        dto.CreatedAt);
}