namespace UI;

public interface IDialogService
{
    Task<string?> PromptNameAsync(string title, string message);
}
