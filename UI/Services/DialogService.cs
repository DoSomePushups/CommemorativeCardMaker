namespace UI;

public sealed class DialogService : IDialogService
{
    public Task<string?> PromptDeckNameAsync() => PromptAsync("Новая колода", "Название колоды");

    public Task<string?> PromptCardNameAsync() => PromptAsync("Новая карта", "Название карты");

    public async Task<Domain.CardKind?> PromptCardKindAsync()
    {
        const string completion = "Обычная карточка";
        const string photo = "Фотокарточка";
        var choice = await Shell.Current.DisplayActionSheetAsync("Вид карточки", "Отмена", null, completion, photo);
        return choice switch
        {
            completion => Domain.CardKind.Completion,
            photo => Domain.CardKind.Photo,
            _ => null
        };
    }

    public Task<bool> ConfirmDeleteCardAsync(string name) => Shell.Current.DisplayAlertAsync(
        "Удалить карточку?", $"«{name}» исчезнет из всех колод.", "Удалить", "Отмена");

    private static async Task<string?> PromptAsync(string title, string message)
    {
        var name = await Shell.Current.DisplayPromptAsync(title, message, "Создать", "Отмена");
        return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
    }
}
