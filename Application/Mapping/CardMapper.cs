using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal static class CardMapper
{
    private static readonly Dictionary<CardKind, ICardKindMapper> _mappers =
        Enum.GetValues<CardKind>()
            .ToDictionary(kind => kind, CreateMapper);

    public static CardDto ConvertToDto(ICard card) => _mappers[card.Kind].ConvertToDto(card);

    public static ICard ConvertToDomain(CardDto dto) => _mappers[GetKind(dto.Kind)].ConvertToDomain(dto);

#pragma warning disable CS8524
    private static ICardKindMapper CreateMapper(CardKind kind) => kind switch
    {
        CardKind.Completion => new CompletionCardMapper(),
        CardKind.Photo => new PhotoCardMapper()
    };
#pragma warning restore CS8524

    private static CardKind GetKind(string kind) =>
        Enum.TryParse(kind, ignoreCase: true, out CardKind parsed) && Enum.IsDefined(parsed)
            ? parsed
            : throw new NotSupportedException($"Unknown card kind: {kind}");
}