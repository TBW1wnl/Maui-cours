using MauiMorpion.Models;

namespace MauiMorpion.Services;

public sealed class FakeGameHistoryService : IGameHistoryService
{
    private readonly List<GameHistoryEntry> _entries = [];

    public void Add(GameHistoryEntry entry)
        => _entries.Insert(0, entry);

    public IReadOnlyList<GameHistoryEntry> GetAll()
        => _entries.AsReadOnly();

    public IReadOnlyList<GameHistoryEntry> GetByMode(GameMode mode)
        => _entries.Where(e => e.Mode == mode).ToList().AsReadOnly();

    public void Clear()
        => _entries.Clear();
}
