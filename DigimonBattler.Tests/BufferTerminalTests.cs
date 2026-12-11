using DigimonBattler.Io;

namespace DigimonBattler.Tests;

// The screen in memory that the browser shows. The same tests as in ExcelClone,
// without colours and cursor, which the game does not use.
public class BufferTerminalTests
{
    private static readonly ConsoleKeyInfo Enter = new('\r', ConsoleKey.Enter, false, false, false);

    [Fact]
    public void Write_Text_PutsItAtTheCursor()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);

        // Act
        terminal.Write("ab");

        // Assert
        Assert.Equal("ab", terminal.Line(0));
    }

    [Fact]
    public void WriteLine_Text_NextWriteStartsOnTheNextLine()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);

        // Act
        terminal.WriteLine("ab");
        terminal.Write("c");

        // Assert
        Assert.Equal("ab", terminal.Line(0));
        Assert.Equal("c", terminal.Line(1));
    }

    [Fact]
    public void Clear_AfterText_EmptiesTheScreenAndStartsAtTheTop()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        terminal.WriteLine("ab");
        terminal.Write("cd");

        // Act
        terminal.Clear();
        terminal.Write("e");

        // Assert
        Assert.Equal("e", terminal.Line(0));
        Assert.Equal("", terminal.Line(1));
    }

    [Fact]
    public void Write_PastTheRightEdge_GoesOnOnTheNextLine()
    {
        // Arrange
        var terminal = new BufferTerminal(3, 2);

        // Act
        terminal.Write("abcd");

        // Assert
        Assert.Equal("abc", terminal.Line(0));
        Assert.Equal("d", terminal.Line(1));
    }

    [Fact]
    public void Write_BelowTheLastLine_IsLeftOut()
    {
        // Arrange
        var terminal = new BufferTerminal(3, 2);

        // Act
        terminal.Write("abcdefgh");

        // Assert
        Assert.Equal("abc", terminal.Line(0));
        Assert.Equal("def", terminal.Line(1));
    }

    [Fact]
    public async Task ReadKeyAsync_NoKeyYet_WaitsUntilAKeyIsPressed()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);

        // Act
        Task<ConsoleKeyInfo> read = terminal.ReadKeyAsync();
        bool doneBefore = read.IsCompleted;
        terminal.Press(Enter);

        // Assert
        Assert.False(doneBefore);
        Assert.Equal(Enter, await read);
    }

    [Fact]
    public async Task ReadKeyAsync_KeyPressedBefore_GivesItAtOnce()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        terminal.Press(Enter);

        // Act
        Task<ConsoleKeyInfo> read = terminal.ReadKeyAsync();

        // Assert
        Assert.True(read.IsCompleted);
        Assert.Equal(Enter, await read);
    }

    [Fact]
    public void ReadKeyAsync_NoKeyYet_TellsThatTheScreenIsReady()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        bool ready = false;
        terminal.ScreenReady += () => ready = true;

        // Act
        _ = terminal.ReadKeyAsync();

        // Assert
        Assert.True(ready);
    }

    [Fact]
    public async Task PauseAsync_AFrameOfTheAnimation_TellsThatTheScreenIsReady()
    {
        // Arrange
        var terminal = new BufferTerminal(10, 3);
        bool ready = false;
        terminal.ScreenReady += () => ready = true;

        // Act
        await terminal.PauseAsync(1);

        // Assert
        Assert.True(ready);
    }
}
