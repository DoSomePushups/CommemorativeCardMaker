namespace UI;

public interface IDialogService
{
    public Task<string?> PromptNameAsync(string title, string message);
}
