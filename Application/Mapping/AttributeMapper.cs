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

    private static readonly Dictionary<AttributeKind, AttributeMapping> Mappings = new()
    {
        [AttributeKind.Author] = new(
            dto => new AuthorAttribute(ReadValue<string>(dto)),
            attribute => WriteValue(((AuthorAttribute)attribute).Value)),

        [AttributeKind.Rating] = new(
            dto => new RatingAttribute(ReadValue<int>(dto)),
            attribute => WriteValue(((RatingAttribute)attribute).Value)),

        [AttributeKind.Category] = new(
            dto => new CategoryAttribute(ReadValue<WorkCategory>(dto)),
            attribute => WriteValue(((CategoryAttribute)attribute).Value))
    };

    public static CardAttribute ToDomain(AttributeDto dto) =>
        Mappings.TryGetValue(GetEnumKind(dto.Kind), out var mapping)
            ? mapping.Read(dto)
            : throw new NotSupportedException($"Unknown attribute kind: {dto.Kind}");

    public static AttributeDto ToDto(CardAttribute attribute) =>
        Mappings.TryGetValue(attribute.Kind, out var mapping)
            ? new AttributeDto(attribute.Kind.ToString(), mapping.Write(attribute))
            : throw new NotSupportedException($"Unknown attribute kind: {attribute.Kind}");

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