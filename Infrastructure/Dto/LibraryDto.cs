using System.Text.Json;

namespace Infrastructure;

public sealed record LibraryDto(int Version, List<CardDto> Cards, List<DeckDto> Decks)
{
    public const int CurrentVersion = 1;
    public static LibraryDto Empty => new(CurrentVersion, [], []);
}

public sealed record CardDto(Guid Id, string Kind, string Name, List<AttributeDto> Attributes);

public sealed record AttributeDto(Guid Id, string Kind, JsonElement? Value);

public sealed record DeckDto(Guid Id, string Name, string Style, List<Guid> Cards);