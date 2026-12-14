namespace UI;

public interface IDialogService
{
    public Task<string?> PromptDeckNameAsync();
    public Task<string?> PromptCardNameAsync();
    public Task<bool> ConfirmDeleteCardAsync(string name);
}
