using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiMorpion.ViewModels;

public partial class Cell : ObservableObject
{
    [ObservableProperty]
    private string symbol = string.Empty;

    [ObservableProperty]
    private bool isWinningCell;
}