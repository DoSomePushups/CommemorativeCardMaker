using Domain;

namespace UI;

public interface IDialogService
{
    public Task<string?> PromptDeckNameAsync();
    public Task<string?> PromptCardNameAsync();
    public Task<CardKind?> PromptCardKindAsync();
    public Task<WorkCategory?> PromptCategoryAsync();
    public Task<DeckStyle?> PromptDeckStyleAsync();
    public Task<CardTemplate?> PromptTemplateAsync(IReadOnlyList<CardTemplate> templates);
    public Task<bool> ConfirmDeleteCardAsync(string name);
    public Task<int> PromptOptionAsync(string title, IReadOnlyList<string> options);
}