using Domain;

namespace UI;

public abstract class CardViewModel(ICard card)
{
    public DateOnly CreatedAt => card.CreatedAt;
    public CardId Id => card.Id;
    public string Name => card.Name;
    public CardKind Kind => card.Kind;
    public int Width => card.Format.Width;
    public int Height => card.Format.Height;
    public string PhotoSource { get; } = PhotoFile.GetPath(GetPhotoFileName(card));
    public bool HasPhoto { get; } = PhotoFile.Exists(GetPhotoFileName(card));
    public bool ShowPlaceholder => !HasPhoto;

    private static string? GetPhotoFileName(ICard card)
        => (card.Attributes.GetValueOrDefault(AttributeKind.Photo) as PhotoAttribute)?.Value;
}