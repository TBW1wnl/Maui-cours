using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace MauiMorpion.ViewModels;

public partial class GameViewModel : ObservableObject
{
    // ── Propriétés bindées ─────────────────────────────────────────────────

    [ObservableProperty]
    private ObservableCollection<Cell> cells = new(Enumerable.Range(0, 9).Select(_ => new Cell()));

    [ObservableProperty]
    private string currentPlayerSymbol = "X";

    [ObservableProperty]
    private string currentPlayerColor = "#F38BA8";

    [ObservableProperty]
    private int scoreX;

    [ObservableProperty]
    private int scoreO;

    // ── État interne ───────────────────────────────────────────────────────

    private bool _isXTurn = true;
    private bool _gameOver = false;

    private static readonly int[][] _winLines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],
        [0, 3, 6], [1, 4, 7], [2, 5, 8],
        [0, 4, 8], [2, 4, 6]
    ];


    [RelayCommand]
    private async Task Play(string indexStr)
    {
        if (_gameOver) return;
        if (!int.TryParse(indexStr, out int index)) return;

        var cell = Cells[index];
        if (!string.IsNullOrEmpty(cell.Symbol)) return;

        cell.Symbol = _isXTurn ? "X" : "O";

        if (CheckWinner(out int[] winLine))
        {
            _gameOver = true;
            HighlightWinLine(winLine);

            if (_isXTurn) ScoreX++;
            else ScoreO++;

            await Shell.Current.DisplayAlert(
                "Victoire !",
                $"Le joueur {(_isXTurn ? "X" : "O")} remporte la partie !",
                "Super !");
            return;
        }

        if (Cells.All(c => !string.IsNullOrEmpty(c.Symbol)))
        {
            _gameOver = true;
            await Shell.Current.DisplayAlert("Match nul", "Personne ne gagne cette fois !", "OK");
            return;
        }

        // Changer de joueur
        _isXTurn = !_isXTurn;
        CurrentPlayerSymbol = _isXTurn ? "X" : "O";
        CurrentPlayerColor = _isXTurn ? "#F38BA8" : "#89B4FA";
    }

    [RelayCommand]
    private void Reset()
    {
        for (int i = 0; i < 9; i++)
        {
            Cells[i].Symbol = string.Empty;
            Cells[i].IsWinningCell = false;
        }

        _isXTurn = true;
        _gameOver = false;
        CurrentPlayerSymbol = "X";
        CurrentPlayerColor = "#F38BA8";
    }


    private bool CheckWinner(out int[] winLine)
    {
        foreach (var line in _winLines)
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