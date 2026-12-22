using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal static class CardMapper
{
    private static readonly Dictionary<CardKind, CardMapping> Mappings
        = Enum.GetValues<CardKind>()
            .ToDictionary(kind => kind, CreateMapping);

    public static ICard Create(string name, CardKind kind) => Mappings[kind].Create(name);

    public static CardDto ConvertToDto(ICard card)
        => MappingGuard.Run(
            $"card {card.Id} of kind {card.Kind}",
            () => new CardDto(
                card.Id.Value,
                card.Kind.ToString(),
                card.Name,
                [.. card.Attributes.Values.Select(AttributeMapper.ConvertToDto)],
                card.CreatedAt));

    public static ICard ConvertToDomain(CardDto dto)
        => MappingGuard.Run(
            $"card dto {dto.Id} of kind '{dto.Kind}'",
            () => Mappings[GetKind(dto.Kind)].Read(dto));

    private static CardMapping CreateMapping(CardKind kind) => kind switch
    {
        CardKind.Completion => GetDefaultMapping(
            (name, id, attributes, createdAt) => new CompletionCard(name, id, attributes, createdAt)),

        CardKind.Photo => GetDefaultMapping(
            (name, id, attributes, createdAt) => new PhotoCard(name, id, attributes, createdAt))
    };

    private static CardMapping GetDefaultMapping<TCard>(
        Func<string, CardId?, IEnumerable<CardAttribute>?, DateOnly, TCard> create)
        where TCard : ICard
        => new(
            name => create(name, null, null, default),
            dto => create(
                dto.Name,
                new CardId(dto.Id),
                [.. dto.Attributes.Select(AttributeMapper.ConvertToDomain)],
                dto.CreatedAt));

    private static CardKind GetKind(string kind) =>
        Enum.TryParse(kind, ignoreCase: true, out CardKind parsed) && Enum.IsDefined(parsed)
            ? parsed
            : throw new NotSupportedException($"Unknown card kind: {kind}");

    private sealed record CardMapping(
        Func<string, ICard> Create,
        Func<CardDto, ICard> Read);
}