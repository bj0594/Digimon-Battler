using DigimonBattler.Io;

namespace DigimonBattler.Tests;

// The same as in ExcelClone, but only the keys the game uses.
public class BrowserKeysTests
{
    [Theory]
    [InlineData("ArrowUp", ConsoleKey.UpArrow, '\0')]
    [InlineData("ArrowDown", ConsoleKey.DownArrow, '\0')]
    [InlineData("ArrowLeft", ConsoleKey.LeftArrow, '\0')]
    [InlineData("ArrowRight", ConsoleKey.RightArrow, '\0')]
    [InlineData("Enter", ConsoleKey.Enter, '\r')]
    [InlineData("Escape", ConsoleKey.Escape, '\u001b')]
    public void FromBrowser_KeyTheGameUses_GivesTheConsoleKey(string browserKey, ConsoleKey key, char character)
    {
        // Act
        ConsoleKeyInfo? result = BrowserKeys.FromBrowser(browserKey);

        // Assert
        Assert.Equal<ConsoleKeyInfo?>(new ConsoleKeyInfo(character, key, false, false, false), result);
    }

    [Theory]
    [InlineData("a")]
    [InlineData("Shift")]
    [InlineData("F5")]
    public void FromBrowser_KeyTheGameDoesNotUse_GivesNothing(string browserKey)
    {
        // Act
        ConsoleKeyInfo? result = BrowserKeys.FromBrowser(browserKey);

        // Assert
        Assert.Null(result);
    }
}
