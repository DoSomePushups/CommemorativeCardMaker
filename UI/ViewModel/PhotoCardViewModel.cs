using Domain;

namespace UI;

public sealed class PhotoCardViewModel(PhotoCard card) : CardViewModel(card)
{
    private const int LabelHeight = 100;

    public string PhotoSource => PhotoFile.GetPath(card.Photo);
    public bool HasPhoto { get; } = PhotoFile.Exists(card.Photo);
    public int PhotoHeight => Height - LabelHeight;
}