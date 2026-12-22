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

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = ErrorHandling.RunAsync(_viewModel.LoadAsync);
    }
}
