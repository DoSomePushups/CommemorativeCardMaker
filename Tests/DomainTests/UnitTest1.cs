using Domain;

namespace DomainTests;

public class CardAndDeckTests
{
    [Fact]
    public void PhotoCardRejectsReview() => Assert.Throws<InvalidOperationException>(() => new PhotoCard("Photo").AddAttribute(new ReviewAttribute("Review")));

    [Theory]
    [InlineData(-1)]
    [InlineData(11)]
    public void RatingOutsideRangeIsRejected(int rating) => Assert.Throws<ArgumentOutOfRangeException>(() => new RatingAttribute(rating));

    [Fact]
    public void DeckStoresEachCardOnceAndCanRemoveIt()
    {
        var deck = new Deck("Deck");
        var id = new CardId(Guid.NewGuid());
        deck.AddCard(id).AddCard(id);
        Assert.Equal(1, deck.Count);
        deck.RemoveCard(id);
        Assert.True(deck.IsEmpty);
    }

    [Fact]
    public void ExplicitCreationDateIsPreserved()
    {
        var date = new DateOnly(2024, 2, 29);
        Assert.Equal(date, new CompletionCard("Card", createdAt: date).CreatedAt);
    }
}
