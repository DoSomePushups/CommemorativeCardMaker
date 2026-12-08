using Domain;

namespace UI;

public class CardViewModel(CardId id, string name, string? author, int? rating)
{
    public CardId Id { get; } = id;
    public string Name { get; } = name;
    public string Author { get; } = author ?? string.Empty;
    public string Rating { get; } = rating is not null ? $"★ {rating}" : string.Empty;
    public bool HasAuthor { get; } = author is not null;
    public bool HasRating { get; } = rating is not null;
}