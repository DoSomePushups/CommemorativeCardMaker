using Domain;

namespace UI;

internal static class CardViewModelFactory
{
#pragma warning disable CS8524
    public static CardViewModel Create(ICard card) => card.Kind switch
    {
        CardKind.Completion => new CompletionCardViewModel((CompletionCard)card),
        CardKind.Photo => new PhotoCardViewModel((PhotoCard)card)
    };
#pragma warning restore CS8524
}