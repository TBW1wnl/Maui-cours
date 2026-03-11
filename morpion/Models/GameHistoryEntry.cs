namespace MauiMorpion.Models;

public record GameHistoryEntry(
    DateTime    PlayedAt,
    GameMode    Mode,
    GameResult  Result,
    string      WinnerLabel
);
