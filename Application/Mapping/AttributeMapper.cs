using System.Text.Json;
using System.Text.Json.Serialization;
using Domain;
using Infrastructure;

namespace ApplicationLayer;

internal static class AttributeMapper
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly Dictionary<AttributeKind, AttributeMapping> Mappings
        = Enum.GetValues<AttributeKind>()
        .ToDictionary(kind => kind, CreateMapping);

    public static CardAttribute ConvertToDomain(AttributeDto dto)
        => MappingGuard.Run(
            $"attribute dto of {dto.Kind} with value {dto.Value}",
            () => Mappings[GetEnumKind(dto.Kind)].Read(dto));

    public static AttributeDto ConvertToDto(CardAttribute attribute)
        => MappingGuard.Run(
            $"attribute of kind {attribute.Kind}",
            () => new AttributeDto(attribute.Kind.ToString(), Mappings[attribute.Kind].Write(attribute)));

    private static AttributeMapping CreateMapping(AttributeKind kind) => kind switch
    {
        AttributeKind.Author => GetDefaultMapping<AuthorAttribute, string>(value => new AuthorAttribute(value)),
        AttributeKind.Rating => GetDefaultMapping<RatingAttribute, int>(value => new RatingAttribute(value)),
        AttributeKind.Category => GetDefaultMapping<CategoryAttribute, WorkCategory>(value => new CategoryAttribute(value)),
        AttributeKind.Photo => GetDefaultMapping<PhotoAttribute, string>(value => new PhotoAttribute(value)),
        AttributeKind.Review => GetDefaultMapping<ReviewAttribute, string>(value => new ReviewAttribute(value)),
        AttributeKind.CompletionDate => GetDefaultMapping<CompletionDateAttribute, DateOnly>(value => new CompletionDateAttribute(value))
    };

    private static AttributeMapping GetDefaultMapping<TAttribute, TValue>(Func<TValue, TAttribute> createAttribute)
        where TAttribute : CardAttribute<TValue>
        => new(
            dto => createAttribute(ReadValue<TValue>(dto)),
            attribute => WriteValue(((TAttribute)attribute).Value));

    private static AttributeKind GetEnumKind(string stringKind)
       => Enum.TryParse(stringKind, ignoreCase: true, out AttributeKind kind)
        && Enum.IsDefined(kind)
        ? kind
        : throw new NotSupportedException($"Unknown attribute kind: {stringKind}");

    private static T ReadValue<T>(AttributeDto dto) =>
        dto.Value is { } value
            ? value.Deserialize<T>(Options)
                ?? throw new InvalidOperationException($"Attribute {dto.Kind} has null value")
            : throw new InvalidOperationException($"Attribute {dto.Kind} has no value");

    private static JsonElement WriteValue<T>(T value) => JsonSerializer.SerializeToElement(value, Options);

    private sealed record AttributeMapping(
        Func<AttributeDto, CardAttribute> Read,
        Func<CardAttribute, JsonElement> Write);
}