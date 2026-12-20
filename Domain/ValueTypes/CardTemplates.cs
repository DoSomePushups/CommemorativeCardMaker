namespace Domain;

public static class CardTemplates
{
    private static readonly IReadOnlyList<CardTemplate> All =
    [
        new("completion-minimal", "Только название", CardKind.Completion,
            new HashSet<AttributeKind>()),

        new("completion-tier", "Для тирлиста", CardKind.Completion,
            new HashSet<AttributeKind>
            {
                AttributeKind.Rating,
                AttributeKind.Category,
                AttributeKind.Photo
            }),

        new("completion-book", "Книга", CardKind.Completion,
            new HashSet<AttributeKind>
            {
                AttributeKind.Author,
                AttributeKind.Rating,
                AttributeKind.Category,
                AttributeKind.CompletionDate
            }),

        new("completion-reviewed", "Книга с отзывом", CardKind.Completion,
            new HashSet<AttributeKind>
            {
                AttributeKind.Author,
                AttributeKind.Rating,
                AttributeKind.Category,
                AttributeKind.Review,
                AttributeKind.CompletionDate
            }),

        new("photo", "Фото", CardKind.Photo,
            new HashSet<AttributeKind>
            {
                AttributeKind.Photo
            })
    ];

    public static IReadOnlyList<CardTemplate> GetForKind(CardKind kind)
        => [.. All.Where(template => template.Kind == kind)];

    public static CardTemplate CreateFull(CardKind kind, IReadOnlySet<AttributeKind> attributes)
        => new("full", "Все поля", kind, attributes);
}