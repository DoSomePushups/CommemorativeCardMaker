using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal interface ICardKindMapper
{
    public CardKind Kind { get; }

    public CardDto ConvertToDto(ICard card);
    public ICard ConvertToDomain(CardDto dto);
}