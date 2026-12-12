using Bunit;
using DigimonBattler.Io;
using DigimonBattler.Web.Components;
using Microsoft.AspNetCore.Components.Web;

namespace DigimonBattler.Web.Tests;

// Renders TerminalView with a BufferTerminal, so the tests can write to it and press keys.
// The same tests as in ExcelClone, without colours, cursor and the text field.
public class TerminalViewTests : BunitContext
{
    private readonly BufferTerminal _terminal = new(20, 4);

    [Fact]
    public void TerminalView_TwoLinesOfText_ShowsEachLine()
    {
        // Arrange
        _terminal.WriteLine("hello");
        _terminal.Write("world");

        // Act
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));

        // Assert
        Assert.Equal(new[] { "hello", "world" }, view.FindAll(".screen .line").Select(line => line.TextContent));
    }

    [Fact]
    public async Task TerminalView_KeyDown_PressesTheKey()
    {
        // Arrange
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));
        Task<ConsoleKeyInfo> read = _terminal.ReadKeyAsync();

        // Act
        view.Find(".terminal").KeyDown(new KeyboardEventArgs { Key = "ArrowUp" });

        // Assert
        Assert.Equal(ConsoleKey.UpArrow, (await read).Key);
    }

    [Fact]
    public async Task TerminalView_TouchKey_PressesTheKey()
    {
        // Arrange
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));
        Task<ConsoleKeyInfo> read = _terminal.ReadKeyAsync();

        // Act
        view.Find("button[data-key=Enter]").Click();

        // Assert
        Assert.Equal(ConsoleKey.Enter, (await read).Key);
    }

    [Fact]
    public void TerminalView_ScreenReady_ShowsWhatWasWritten()
    {
        // Arrange
        var view = Render<TerminalView>(parameters => parameters.Add(v => v.Terminal, _terminal));

        // Act
        _terminal.Write("later");
        _ = _terminal.ReadKeyAsync();

        // Assert
        view.WaitForAssertion(() => Assert.Equal("later", view.Find(".line").TextContent));
    }
}
