using ApplicationLayer;

namespace UI;

public sealed class GroupTemplateSelector : DataTemplateSelector
{
    public DataTemplate? TierTemplate { get; set; }
    public DataTemplate? TimelineTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        var group = (CardGroupViewModel)item;

#pragma warning disable CS8524
        return group.Kind switch
        {
            VisualizationKind.TierList => TierTemplate!,
            VisualizationKind.Timeline => TimelineTemplate!
        };
#pragma warning restore CS8524
    }
}