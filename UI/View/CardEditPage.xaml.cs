namespace UI;

public partial class CardEditPage : ContentPage
{
    private readonly CardEditViewModel _viewModel;

    public CardEditPage(CardEditViewModel viewModel)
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