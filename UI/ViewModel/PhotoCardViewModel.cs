using Domain;

namespace UI;

public sealed class PhotoCardViewModel(PhotoCard card) : CardViewModel(card)
{
    public string PhotoSource { get; } = PhotoFile.GetPath(card.Photo);
    public bool HasPhoto { get; } = card.Photo is not null;
}