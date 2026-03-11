using MauiMorpion.ViewModels;

namespace MauiMorpion.Views;

public partial class HistoryPage : ContentPage
{
    private readonly HistoryViewModel _vm;

    public HistoryPage(HistoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _vm = viewModel;
    }

    // Rafraîchit la liste à chaque fois que la page devient visible
    // (une nouvelle partie peut avoir été jouée entre-temps)
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.Refresh();
    }
}
