namespace MauiMorpion.Services;

public sealed class IAPlayer : IAiPlayer
{
    private static readonly int[][] WinLines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],   // lignes
        [0, 3, 6], [1, 4, 7], [2, 5, 8],   // colonnes
        [0, 4, 8], [2, 4, 6]               // diagonales
    ];

    public int GetBestMove(string[] board, string aiSymbol, string humanSymbol)
    {
        int bestScore = int.MinValue;
        int bestMove  = FirstEmptyCell(board);

        for (int i = 0; i < 9; i++)
        {
            if (!string.IsNullOrEmpty(board[i])) continue;

            board[i] = aiSymbol;
            int score = Minimax(board, aiSymbol, humanSymbol, isMaximizing: false, depth: 0);
            board[i] = string.Empty;

            if (score > bestScore)
            {
                bestScore = score;
                bestMove  = i;
            }
        }

        return bestMove;
    }

    private static int Minimax(
        string[] board,
        string   aiSymbol,
        string   humanSymbol,
        bool     isMaximizing,
        int      depth)
    {
        string? winner = GetWinner(board);
        if (winner == aiSymbol)    return  10 - depth;
        if (winner == humanSymbol) return depth - 10;
        if (IsBoardFull(board))    return 0;

        if (isMaximizing)
        {
            int best = int.MinValue;
            for (int i = 0; i < 9; i++)
            {
                if (!string.IsNullOrEmpty(board[i])) continue;
                board[i] = aiSymbol;
                best     = Math.Max(best, Minimax(board, aiSymbol, humanSymbol, false, depth + 1));
                board[i] = string.Empty;
            }
            return best;
        }
        else
        {
            int best = int.MaxValue;
            for (int i = 0; i < 9; i++)
            {
                if (!string.IsNullOrEmpty(board[i])) continue;
                board[i] = humanSymbol;
                best     = Math.Min(best, Minimax(board, aiSymbol, humanSymbol, true, depth + 1));
                board[i] = string.Empty;
            }
            return best;
        }
    }

    private static string? GetWinner(string[] board)
    {
        foreach (var line in WinLines)
        {
            var a = board[line[0]];
            if (!string.IsNullOrEmpty(a)
                && a == board[line[1]]
                && a == board[line[2]])
                return a;
        }
        return null;
    }

    private static bool IsBoardFull(string[] board)
        => board.All(c => !string.IsNullOrEmpty(c));

    private static int FirstEmptyCell(string[] board)
    {
        for (int i = 0; i < board.Length; i++)
            if (string.IsNullOrEmpty(board[i])) return i;
        return 0;
    }
}
