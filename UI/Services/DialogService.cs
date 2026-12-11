namespace UI;

public sealed class DialogService : IDialogService
{
    public Task<string?> PromptDeckNameAsync() => PromptAsync("Новая колода", "Название колоды");

    public Task<string?> PromptCardNameAsync() => PromptAsync("Новая карта", "Название карты");

    private static async Task<string?> PromptAsync(string title, string message)
    {
        var name = await Shell.Current.DisplayPromptAsync(title, message, "Создать", "Отмена");
        return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
    }
}