using SQLite;

namespace MauiMorpion.Models;

[Table("GameHistory")]
public sealed class GameHistoryEntryEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public long PlayedAtTicks { get; set; }

    public int Mode { get; set; }

    public int Result { get; set; }

    public string WinnerLabel { get; set; } = string.Empty;

    public static GameHistoryEntryEntity FromDomain(GameHistoryEntry entry) => new()
    {
        PlayedAtTicks = entry.PlayedAt.ToUniversalTime().Ticks,
        Mode          = (int)entry.Mode,
        Result        = (int)entry.Result,
        WinnerLabel   = entry.WinnerLabel
    };

    public GameHistoryEntry ToDomain() => new(
        PlayedAt:    new DateTime(PlayedAtTicks, DateTimeKind.Utc).ToLocalTime(),
        Mode:        (GameMode)Mode,
        Result:      (GameResult)Result,
        WinnerLabel: WinnerLabel
    );
}
