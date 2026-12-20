using Domain;

namespace UI;

public sealed class DialogService : IDialogService
{
    private static readonly DeckStyle[] SelectableStyles =
    [
        DeckStyle.Default,
        DeckStyle.Game,
        DeckStyle.Book,
        DeckStyle.Movie,
        DeckStyle.Travel,
        DeckStyle.Birthday,
        DeckStyle.Music
    ];

    public Task<string?> PromptDeckNameAsync()
        => PromptAsync("Новая колода", "Название колоды");

    public Task<string?> PromptCardNameAsync()
        => PromptAsync("Новая карта", "Название карты");

    public Task<CardKind?> PromptCardKindAsync()
        => PromptValuesAsync("Вид карточки", Enum.GetValues<CardKind>(), CardKindNames.GetName);

    public Task<WorkCategory?> PromptCategoryAsync()
        => PromptValuesAsync("Категория", Enum.GetValues<WorkCategory>(), WorkCategoryNames.GetName);

    public Task<DeckStyle?> PromptDeckStyleAsync()
        => PromptValuesAsync("Стиль колоды", SelectableStyles, DeckStyleNames.GetName);

    public async Task<CardTemplate?> PromptTemplateAsync(IReadOnlyList<CardTemplate> templates)
    {
        var names = templates.Select(template => template.Title).ToArray();
        var index = await ChooseIndexAsync("Шаблон заполнения", names);

        return index < 0 ? null : templates[index];
    }

    public Task<bool> ConfirmDeleteCardAsync(string name)
        => Shell.Current.DisplayAlertAsync(
            "Удалить карточку?",
            $"«{name}» исчезнет из всех колод.",
            "Удалить",
            "Отмена");

    public Task<int> PromptOptionAsync(string title, IReadOnlyList<string> options)
        => ChooseIndexAsync(title, [.. options]);

    private static async Task<string?> PromptAsync(string title, string message)
    {
        var name = await Shell.Current.DisplayPromptAsync(title, message, "Создать", "Отмена");

        return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
    }

    private static async Task<int> ChooseIndexAsync(string title, string[] names)
    {
        var chosen = await Shell.Current.DisplayActionSheetAsync(title, "Отмена", null, names);

        return Array.IndexOf(names, chosen);
    }

    private static async Task<T?> PromptValuesAsync<T>(
        string title,
        IReadOnlyList<T> values,
        Func<T, string> getName)
        where T : struct, Enum
    {
        var names = values.Select(getName).ToArray();
        var index = await ChooseIndexAsync(title, names);

        return index < 0 ? null : values[index];
    }
}