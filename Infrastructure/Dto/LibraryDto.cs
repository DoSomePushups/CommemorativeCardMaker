using System.Text.Json;

namespace Infrastructure;

public sealed record LibraryDto(int Version, List<CardDto> Cards, List<DeckDto> Decks)
{
    public const int CurrentVersion = 1;
    public static LibraryDto Empty => new(CurrentVersion, [], []);
}

public sealed record CardDto(Guid Id, string Kind, string Name, List<AttributeDto> Attributes, DateOnly CreatedAt = default);

public sealed record AttributeDto(string Kind, JsonElement? Value);

public sealed record DeckDto(Guid Id, string Name, string Style, bool IsMain, List<Guid> Cards);