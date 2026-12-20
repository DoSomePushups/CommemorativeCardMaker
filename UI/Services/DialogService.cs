using Domain;

namespace UI;

public sealed class DialogService : IDialogService
{
    public Task<string?> PromptDeckNameAsync() => PromptAsync("Новая колода", "Название колоды");

    public Task<string?> PromptCardNameAsync() => PromptAsync("Новая карта", "Название карты");

    public async Task<CardKind?> PromptCardKindAsync()
    {
        const string completion = "Обычная карточка";
        const string photo = "Фотокарточка";
        var choice = await Shell.Current.DisplayActionSheetAsync("Вид карточки", "Отмена", null, completion, photo);
        return choice switch
        {
            completion => CardKind.Completion,
            photo => CardKind.Photo,
            _ => null
        };
    }

    public Task<bool> ConfirmDeleteCardAsync(string name) => Shell.Current.DisplayAlertAsync(
        "Удалить карточку?", $"«{name}» исчезнет из всех колод.", "Удалить", "Отмена");

    public async Task<DeckStyle?> PromptDeckStyleAsync()
    {
        var styles = GetSelectableStyles();
        var names = styles.Select(DeckStyleNames.GetName).ToArray();
        var chosen = await Shell.Current.DisplayActionSheetAsync("Стиль колоды", "Отмена", null, names);
        var index = Array.IndexOf(names, chosen);
        return index < 0 ? null : styles[index];
    }

    public async Task<CardTemplate?> PromptTemplateAsync(IReadOnlyList<CardTemplate> templates)
    {
        var titles = templates.Select(template => template.Title).ToArray();
        var chosen = await Shell.Current.DisplayActionSheetAsync("Шаблон заполнения", "Отмена", null, titles);
        var index = Array.IndexOf(titles, chosen);
        return index < 0 ? null : templates[index];
    }

    private static async Task<string?> PromptAsync(string title, string message)
    {
        var name = await Shell.Current.DisplayPromptAsync(title, message, "Создать", "Отмена");
        return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
    }

    private static DeckStyle[] GetSelectableStyles()
        => [
            DeckStyle.Default,
            DeckStyle.Game,
            DeckStyle.Book,
            DeckStyle.Movie,
            DeckStyle.Travel,
            DeckStyle.Birthday,
            DeckStyle.Music
            ];
}
