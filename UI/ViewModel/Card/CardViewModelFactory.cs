using Domain;

namespace UI;

internal static class CardViewModelFactory
{
    public static CardViewModel Create(ICard card) => card.Kind switch
    {
        CardKind.Completion => new CompletionCardViewModel((CompletionCard)card),
        CardKind.Photo => new PhotoCardViewModel((PhotoCard)card)
    };
}