using Domain;

namespace UI;

public sealed class PhotoCardViewModel(PhotoCard card) : CardViewModel(card)
{
    private const int LabelHeight = 100;

    public int PhotoHeight => Height - LabelHeight;
}