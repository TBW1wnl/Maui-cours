namespace MauiMorpion.Services;

public interface IAiPlayer
{
    int GetBestMove(string[] board, string aiSymbol, string humanSymbol);
}
