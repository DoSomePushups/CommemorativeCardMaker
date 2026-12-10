namespace UI;

public sealed class DialogService : IDialogService
{
    public async Task<string?> PromptNameAsync(string title, string message)
    {
        var name = await Shell.Current.DisplayPromptAsync(title, message, "Создать", "Отмена");

        return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
    }
}
