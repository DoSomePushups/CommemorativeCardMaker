namespace UI;

public partial class MainPage : ContentPage
{
    private readonly DecksViewModel _viewModel;

    public MainPage(DecksViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}
