using MauiMorpion.ViewModels;

namespace MauiMorpion.Views;

public partial class GamePage : ContentPage
{
    public GamePage(GameViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnHistoryClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(HistoryPage));
}
