using MauiMorpion.Models;

namespace MauiMorpion.Services;

public interface IGameHistoryService
{
    void Add(GameHistoryEntry entry);

    IReadOnlyList<GameHistoryEntry> GetAll();

    IReadOnlyList<GameHistoryEntry> GetByMode(GameMode mode);

    void Clear();
}
