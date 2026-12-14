using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal sealed class PhotoCardMapper : ICardKindMapper
{
    public CardKind Kind => CardKind.Photo;

    public CardDto ConvertToDto(ICard card) => new(
        card.Id.Value,
        CardKind.Photo.ToString(),
        card.Name,
        [.. card.Attributes.Values.Select(AttributeMapper.ConvertToDto)],
        card.CreatedAt);

    public ICard ConvertToDomain(CardDto dto) => new PhotoCard(
        dto.Name,
        new CardId(dto.Id),
        [.. dto.Attributes.Select(AttributeMapper.ConvertToDomain)],
        dto.CreatedAt);
}