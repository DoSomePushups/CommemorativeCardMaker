using Domain;

namespace UI;

public interface IDialogService
{
    public Task<string?> PromptDeckNameAsync();
    public Task<string?> PromptCardNameAsync();
    public Task<Domain.CardKind?> PromptCardKindAsync();
    public Task<bool> ConfirmDeleteCardAsync(string name);
    public Task<DeckStyle?> PromptDeckStyleAsync();
}
