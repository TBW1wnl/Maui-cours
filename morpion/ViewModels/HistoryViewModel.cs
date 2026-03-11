using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiMorpion.Models;
using MauiMorpion.Services;
using System.Collections.ObjectModel;

namespace MauiMorpion.ViewModels;

public sealed record HistoryRow(
    string DateLabel,
    string ModeLabel,
    string WinnerLabel,
    string ResultEmoji,
    string ResultColor
);

public partial class HistoryViewModel : ObservableObject
{
    private readonly IGameHistoryService _history;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BtnAllBackground),  nameof(BtnAllTextColor))]
    [NotifyPropertyChangedFor(nameof(BtnPvPBackground),  nameof(BtnPvPTextColor))]
    [NotifyPropertyChangedFor(nameof(BtnAiBackground),   nameof(BtnAiTextColor))]
    private GameMode? activeFilter = null;

    public string BtnAllBackground => ActiveFilter is null  ? "#89B4FA" : "#313244";
    public string BtnAllTextColor  => ActiveFilter is null  ? "#1E1E2E" : "#A6ADC8";
    public string BtnPvPBackground => ActiveFilter == GameMode.PlayerVsPlayer ? "#89B4FA" : "#313244";
    public string BtnPvPTextColor  => ActiveFilter == GameMode.PlayerVsPlayer ? "#1E1E2E" : "#A6ADC8";
    public string BtnAiBackground  => ActiveFilter == GameMode.PlayerVsAI     ? "#89B4FA" : "#313244";
    public string BtnAiTextColor   => ActiveFilter == GameMode.PlayerVsAI     ? "#1E1E2E" : "#A6ADC8";

    [ObservableProperty]
    private ObservableCollection<HistoryRow> rows = [];

    [ObservableProperty] private int totalGames;
    [ObservableProperty] private int totalWins;
    [ObservableProperty] private int totalLosses;
    [ObservableProperty] private int totalDraws;

    public HistoryViewModel(IGameHistoryService history)
    {
        _history = history;
    }

    public void Refresh() => ApplyFilter(ActiveFilter);

    [RelayCommand]
    private void FilterAll() => ApplyFilter(null);

    [RelayCommand]
    private void FilterPvP() => ApplyFilter(GameMode.PlayerVsPlayer);

    [RelayCommand]
    private void FilterAi()  => ApplyFilter(GameMode.PlayerVsAI);

    [RelayCommand]
    private void ClearHistory()
    {
        _history.Clear();
        ApplyFilter(ActiveFilter);
    }

    private void ApplyFilter(GameMode? filter)
    {
        ActiveFilter = filter;

        var source = filter is null
            ? _history.GetAll()
            : _history.GetByMode(filter.Value);

        Rows = new ObservableCollection<HistoryRow>(source.Select(ToRow));

        TotalGames  = source.Count;
        TotalWins   = source.Count(e => e.Result == GameResult.Win);
        TotalLosses = source.Count(e => e.Result == GameResult.Loss);
        TotalDraws  = source.Count(e => e.Result == GameResult.Draw);
    }

    private static HistoryRow ToRow(GameHistoryEntry e) => new(
        DateLabel:   e.PlayedAt.ToString("dd/MM HH:mm"),
        ModeLabel:   e.Mode == GameMode.PlayerVsAI ? "Joueur vs IA" : "Joueur vs Joueur",
        WinnerLabel: e.WinnerLabel,
        ResultEmoji: e.Result switch
        {
            GameResult.Win  => "Victoires",
            GameResult.Loss => "Défaites",
            _               => "Egalités"
        },
        ResultColor: e.Result switch
        {
            GameResult.Win  => "#A6E3A1",
            GameResult.Loss => "#F38BA8",
            _               => "#A6ADC8"
        }
    );
}
