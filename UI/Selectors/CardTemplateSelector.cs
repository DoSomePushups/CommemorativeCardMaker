using Domain;

namespace UI;

public sealed class CardTemplateSelector : DataTemplateSelector
{
    public DataTemplate? CompletionTemplate { get; set; }
    public DataTemplate? PhotoTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        var viewModel = (CardViewModel)item;

#pragma warning disable CS8524
        return viewModel.Kind switch
        {
            CardKind.Completion => CompletionTemplate!,
            CardKind.Photo => PhotoTemplate!
        };
#pragma warning restore CS8524
    }
}