namespace UI;

public partial class DeckPage : ContentPage
{
    private readonly DeckViewModel _viewModel;

    public DeckPage(DeckViewModel viewModel)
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

    private async void OnBackToDecksTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}