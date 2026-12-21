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

    public string ThumbnailSource
        => PhotoFile.GetPath((card.Attributes.GetValueOrDefault(AttributeKind.Photo) as PhotoAttribute)?.Value);

    public bool HasThumbnail
        => PhotoFile.Exists((card.Attributes.GetValueOrDefault(AttributeKind.Photo) as PhotoAttribute)?.Value);
}