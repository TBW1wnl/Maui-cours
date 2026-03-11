using MauiMorpion.Models;
using SQLite;

namespace MauiMorpion.Services;

public sealed class SQLiteGameHistoryService : IGameHistoryService, IAsyncDisposable
{
    private const string DbFileName = "game_history.db3";

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create    |
        SQLiteOpenFlags.SharedCache;

    private readonly SQLiteAsyncConnection _db;

    public SQLiteGameHistoryService()
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, DbFileName);
        _db = new SQLiteAsyncConnection(dbPath, Flags);
    }

    public Task InitAsync()
        => _db.CreateTableAsync<GameHistoryEntryEntity>();

    public void Add(GameHistoryEntry entry)
        => _ = AddAsync(entry);

    public IReadOnlyList<GameHistoryEntry> GetAll()
        => GetAllAsync().GetAwaiter().GetResult();

    public IReadOnlyList<GameHistoryEntry> GetByMode(GameMode mode)
        => GetByModeAsync(mode).GetAwaiter().GetResult();

    public void Clear()
        => _ = ClearAsync();

    public async Task AddAsync(GameHistoryEntry entry)
    {
        try
        {
            var entity = GameHistoryEntryEntity.FromDomain(entry);
            await _db.InsertAsync(entity);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[History] Erreur insertion : {ex.Message}");
        }
    }

    public async Task<IReadOnlyList<GameHistoryEntry>> GetAllAsync()
    {
        var entities = await _db
            .Table<GameHistoryEntryEntity>()
            .OrderByDescending(e => e.PlayedAtTicks)
            .ToListAsync();

        return entities.Select(e => e.ToDomain()).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<GameHistoryEntry>> GetByModeAsync(GameMode mode)
    {
        int modeInt  = (int)mode;
        var entities = await _db
            .Table<GameHistoryEntryEntity>()
            .Where(e => e.Mode == modeInt)
            .OrderByDescending(e => e.PlayedAtTicks)
            .ToListAsync();

        return entities.Select(e => e.ToDomain()).ToList().AsReadOnly();
    }

    public async Task ClearAsync()
    {
        try
        {
            await _db.DeleteAllAsync<GameHistoryEntryEntity>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[History] Erreur clear : {ex.Message}");
        }
    }

    public async ValueTask DisposeAsync()
        => await _db.CloseAsync();
}
