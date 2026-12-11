using DigimonBattler.Io;

namespace DigimonBattler.Tests;

// The game run against a BufferTerminal: keys in, screen out.
// Terminal.Current is shared, so these tests run one at a time.
[Collection("Terminal")]
public class DigimonBattlerAppTests
{
    [Fact]
    public void RunAsync_Starts_AsksForTheAttribute()
    {
        // Arrange
        var terminal = new BufferTerminal(80, 30);
        Terminal.Current = terminal;
        List<Digimon> digimonList =
        [
            new Digimon { Name = "Agumon", Stage = "Rookie", Attribute = "Fire", MaxHp = 100, MaxSp = 50 },
            new Digimon { Name = "Gabumon", Stage = "Rookie", Attribute = "Water", MaxHp = 100, MaxSp = 50 },
        ];

        // Act
        _ = DigimonBattlerApp.RunAsync(digimonList, []);

        // Assert
        IEnumerable<string> screen = Enumerable.Range(0, terminal.Height).Select(terminal.Line);
        Assert.Contains(screen, line => line.Contains("CHOOSE ATTRIBUTE"));
    }
}
