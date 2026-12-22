namespace UI;

public partial class VisualizationPage : ContentPage
{
    private readonly VisualizationViewModel _viewModel;

    public VisualizationPage(VisualizationViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = ErrorHandling.RunAsync(_viewModel.LoadAsync);
    }

    private async void OnBackTapped(object sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("..");
}