using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiMorpion.Models;
using MauiMorpion.Services;
using System.Collections.ObjectModel;

namespace MauiMorpion.ViewModels;

public partial class GameViewModel : ObservableObject
{
    private readonly IAiPlayer            _aiPlayer;
    private readonly IGameHistoryService  _history;

    [ObservableProperty]
    private ObservableCollection<Cell> cells =
        new(Enumerable.Range(0, 9).Select(_ => new Cell()));

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TurnLabel))]
    private string currentPlayerSymbol = "X";

    [ObservableProperty]
    private string currentPlayerColor = "#F38BA8";

    [ObservableProperty]
    private int scoreX;

    [ObservableProperty]
    private int scoreO;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsVsAi))]
    [NotifyPropertyChangedFor(nameof(TurnLabel))]
    [NotifyPropertyChangedFor(nameof(ScoreOLabel))]
    [NotifyPropertyChangedFor(nameof(BtnPvPBackground))]
    [NotifyPropertyChangedFor(nameof(BtnPvPTextColor))]
    [NotifyPropertyChangedFor(nameof(BtnAiBackground))]
    [NotifyPropertyChangedFor(nameof(BtnAiTextColor))]
    private GameMode gameMode = GameMode.PlayerVsPlayer;

    public bool IsVsAi => GameMode == GameMode.PlayerVsAI;

    private const string AiSymbol    = "O";
    private const string HumanSymbol = "X";

    public string TurnLabel   => IsVsAi && CurrentPlayerSymbol == AiSymbol
                                   ? "Tour de l'IA…"
                                   : $"Tour du joueur {CurrentPlayerSymbol}";

    public string ScoreOLabel => IsVsAi ? "IA" : "O Joueur O";

    public string BtnPvPBackground => IsVsAi ? "#313244" : "#89B4FA";
    public string BtnPvPTextColor  => IsVsAi ? "#A6ADC8" : "#1E1E2E";
    public string BtnAiBackground  => IsVsAi ? "#89B4FA" : "#313244";
    public string BtnAiTextColor   => IsVsAi ? "#1E1E2E" : "#A6ADC8";

    private bool _isXTurn  = true;
    private bool _gameOver = false;

    private static readonly int[][] WinLines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],
        [0, 3, 6], [1, 4, 7], [2, 5, 8],
        [0, 4, 8], [2, 4, 6]
    ];

    public GameViewModel(IAiPlayer aiPlayer, IGameHistoryService history)
    {
        _aiPlayer = aiPlayer;
        _history  = history;
    }

    [RelayCommand]
    private async Task Play(string indexStr)
    {
        if (_gameOver) return;
        if (!int.TryParse(indexStr, out int index)) return;
        if (IsVsAi && CurrentPlayerSymbol == AiSymbol) return;

        var cell = Cells[index];
        if (!string.IsNullOrEmpty(cell.Symbol)) return;

        await ApplyMoveAsync(index);
        if (_gameOver) return;

        if (IsVsAi && CurrentPlayerSymbol == AiSymbol)
        {
            await Task.Delay(300);
            await PlayAiTurnAsync();
        }
    }

    [RelayCommand]
    private void SetGameMode(GameMode mode)
    {
        GameMode = mode;
        ResetInternal();
    }

    [RelayCommand]
    private void Reset() => ResetInternal();

    private async Task PlayAiTurnAsync()
    {
        if (_gameOver) return;
        string[] snapshot = Cells.Select(c => c.Symbol).ToArray();
        int aiMove = _aiPlayer.GetBestMove(snapshot, AiSymbol, HumanSymbol);
        await ApplyMoveAsync(aiMove);
    }

    private async Task ApplyMoveAsync(int index)
    {
        Cells[index].Symbol = CurrentPlayerSymbol;

        if (CheckWinner(out int[] winLine))
        {
            _gameOver = true;
            HighlightWinLine(winLine);

            string winner = CurrentPlayerSymbol;
            if (winner == "X") ScoreX++;
            else ScoreO++;

            GameResult result;
            string     winnerLabel;

            if (IsVsAi)
            {
                (result, winnerLabel) = winner == HumanSymbol
                    ? (GameResult.Win,  "Joueur X")
                    : (GameResult.Loss, "IA");
            }
            else
            {
                result      = GameResult.Win;
                winnerLabel = $"Joueur {winner}";
            }

            _history.Add(new GameHistoryEntry(DateTime.Now, GameMode, result, winnerLabel));

            string message = IsVsAi && winner == AiSymbol
                ? "L'IA remporte la partie !"
                : $"Le joueur {winner} remporte la partie !";

            await Shell.Current.DisplayAlertAsync("Victoire !", message, "Super !");
            return;
        }

        if (Cells.All(c => !string.IsNullOrEmpty(c.Symbol)))
        {
            _gameOver = true;
            _history.Add(new GameHistoryEntry(DateTime.Now, GameMode, GameResult.Draw, "Match nul"));
            await Shell.Current.DisplayAlertAsync("Match nul", "Personne ne gagne cette fois !", "OK");
            return;
        }

        ToggleTurn();
    }

    private void ToggleTurn()
    {
        _isXTurn            = !_isXTurn;
        CurrentPlayerSymbol = _isXTurn ? "X" : "O";
        CurrentPlayerColor  = _isXTurn ? "#F38BA8" : "#89B4FA";
        OnPropertyChanged(nameof(TurnLabel));
    }

    private void ResetInternal()
    {
        foreach (var cell in Cells)
        {
            cell.Symbol        = string.Empty;
            cell.IsWinningCell = false;
        }

        _isXTurn            = true;
        _gameOver           = false;
        CurrentPlayerSymbol = "X";
        CurrentPlayerColor  = "#F38BA8";
        OnPropertyChanged(nameof(TurnLabel));
    }

    private bool CheckWinner(out int[] winLine)
    {
        foreach (var line in WinLines)
        {
            var a = Cells[line[0]].Symbol;
            if (!string.IsNullOrEmpty(a)
                && a == Cells[line[1]].Symbol
                && a == Cells[line[2]].Symbol)
            {
                winLine = line;
                return true;
            }
        }
        winLine = [];
        return false;
    }

    private void HighlightWinLine(int[] line)
    {
        foreach (int i in line)
            Cells[i].IsWinningCell = true;
    }
}
