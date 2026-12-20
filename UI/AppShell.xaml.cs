namespace UI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(DeckPage), typeof(DeckPage));
        Routing.RegisterRoute(nameof(CardEditPage), typeof(CardEditPage));
        Routing.RegisterRoute(nameof(VisualizationPage), typeof(VisualizationPage));
    }
}
