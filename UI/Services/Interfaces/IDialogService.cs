using Domain;

namespace UI;

public interface IDialogService
{
    public Task<string?> PromptDeckNameAsync();
    public Task<string?> PromptCardNameAsync();
    public Task<DeckStyle?> PromptDeckStyleAsync();
}
