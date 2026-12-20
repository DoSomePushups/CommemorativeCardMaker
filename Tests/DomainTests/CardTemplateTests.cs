using Domain;

namespace DomainTests;

public class CardTemplateTests
{
    [Theory]
    [InlineData(CardKind.Completion)]
    [InlineData(CardKind.Photo)]
    public void EveryTemplateFitsAllowedAttributesOfItsKind(CardKind kind)
    {
        var allowed = CreateCard(kind).AllowedAttributes;
        var violations = CardTemplates.GetForKind(kind)
            .SelectMany(template => template.Attributes)
            .Where(attribute => !allowed.Contains(attribute))
            .ToList();

        Assert.Empty(violations);
    }

    [Theory]
    [InlineData(CardKind.Completion)]
    [InlineData(CardKind.Photo)]
    public void EveryKindHasAtLeastOneTemplate(CardKind kind)
        => Assert.NotEmpty(CardTemplates.GetForKind(kind));

    [Fact]
    public void TemplateKeysAndTitlesAreUnique()
    {
        var all = Enum.GetValues<CardKind>()
            .SelectMany(CardTemplates.GetForKind)
            .ToList();

        Assert.Equal(all.Count, all.Select(template => template.Key).Distinct().Count());
        Assert.Equal(all.Count, all.Select(template => template.Title).Distinct().Count());
    }

    private static ICard CreateCard(CardKind kind) => kind switch
    {
        CardKind.Completion => new CompletionCard("Test"),
        CardKind.Photo => new PhotoCard("Test"),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}