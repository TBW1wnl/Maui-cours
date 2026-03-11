using Moq;
using Xunit;
using MauiMorpion.ViewModels;
using MauiMorpion.Services;
using MauiMorpion.Models;

namespace MauiMorpion.Tests;

public class GameViewModelTests
{
    private readonly Mock<IAiPlayer> _aiMock;
    private readonly Mock<IGameHistoryService> _historyMock;

    private readonly GameViewModel _vm;

    public GameViewModelTests()
    {
        _aiMock = new Mock<IAiPlayer>();
        _historyMock = new Mock<IGameHistoryService>();

        _vm = new GameViewModel(_aiMock.Object, _historyMock.Object);
    }

    [Fact]
    public void InitialState_ShouldBeCorrect()
    {
        Assert.Equal(9, _vm.Cells.Count);
        Assert.All(_vm.Cells, c => Assert.Equal(string.Empty, c.Symbol));

        Assert.Equal("X", _vm.CurrentPlayerSymbol);
        Assert.Equal("#F38BA8", _vm.CurrentPlayerColor);

        Assert.Equal(0, _vm.ScoreX);
        Assert.Equal(0, _vm.ScoreO);

        Assert.Equal(GameMode.PlayerVsPlayer, _vm.GameMode);
    }

    [Fact]
    public async Task Play_ShouldPlaceSymbol()
    {
        await _vm.PlayCommand.ExecuteAsync("0");

        Assert.Equal("X", _vm.Cells[0].Symbol);
    }

    [Fact]
    public async Task Play_ShouldSwitchPlayer()
    {
        await _vm.PlayCommand.ExecuteAsync("0");

        Assert.Equal("O", _vm.CurrentPlayerSymbol);
    }

    [Fact]
    public async Task Play_ShouldIgnoreInvalidIndex()
    {
        await _vm.PlayCommand.ExecuteAsync("invalid");

        Assert.All(_vm.Cells, c => Assert.Equal(string.Empty, c.Symbol));
    }

    [Fact]
    public async Task Play_ShouldIgnoreAlreadyFilledCell()
    {
        await _vm.PlayCommand.ExecuteAsync("0");
        await _vm.PlayCommand.ExecuteAsync("0");

        Assert.Equal("X", _vm.Cells[0].Symbol);
    }

    [Fact]
    public void SetGameMode_ShouldResetBoard()
    {
        _vm.Cells[0].Symbol = "X";

        _vm.SetGameModeCommand.Execute(GameMode.PlayerVsAI);

        Assert.All(_vm.Cells, c => Assert.Equal(string.Empty, c.Symbol));
        Assert.True(_vm.IsVsAi);
    }

    [Fact]
    public void Reset_ShouldClearBoard()
    {
        _vm.Cells[0].Symbol = "X";

        _vm.ResetCommand.Execute(null);

        Assert.All(_vm.Cells, c => Assert.Equal(string.Empty, c.Symbol));
        Assert.Equal("X", _vm.CurrentPlayerSymbol);
    }

    [Fact]
    public async Task Play_InVsAiMode_ShouldTriggerAiMove()
    {
        _vm.SetGameModeCommand.Execute(GameMode.PlayerVsAI);

        _aiMock
            .Setup(a => a.GetBestMove(It.IsAny<string[]>(), "O", "X"))
            .Returns(1);

        await _vm.PlayCommand.ExecuteAsync("0");

        Assert.Equal("X", _vm.Cells[0].Symbol);
        Assert.Equal("O", _vm.Cells[1].Symbol);
    }

    [Fact]
    public async Task Play_ShouldCallAiService()
    {
        _vm.SetGameModeCommand.Execute(GameMode.PlayerVsAI);

        _aiMock
            .Setup(a => a.GetBestMove(It.IsAny<string[]>(), "O", "X"))
            .Returns(1);

        await _vm.PlayCommand.ExecuteAsync("0");

        _aiMock.Verify(a =>
            a.GetBestMove(It.IsAny<string[]>(), "O", "X"),
            Times.Once);
    }
}