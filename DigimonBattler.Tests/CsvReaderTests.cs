namespace DigimonBattler.Tests;

// The CSV lines made into Digimon and Moves. The tests give the lines, so no file is read.
public class CsvReaderTests
{
    private const string DigimonHeader =
        "Number,Digimon,Stage,Type,Attribute,Memory,Equip Slots,Lv 50 HP,Lv50 SP,Lv50 Atk,Lv50 Def,Lv50 Int,Lv50 Spd";

    [Fact]
    public void ParseDigimon_OneLineAfterTheHeader_GivesTheDigimonWithFullHpAndSp()
    {
        // Arrange
        string[] lines = [DigimonHeader, "1,Kuramon,Baby,Free,Neutral,2,0,590,77,79,69,68,95"];

        // Act
        Digimon digimon = Assert.Single(CsvReader.ParseDigimon(lines));

        // Assert
        Assert.Equal("Kuramon", digimon.Name);
        Assert.Equal("Baby", digimon.Stage);
        Assert.Equal("Neutral", digimon.Attribute);
        Assert.Equal(590, digimon.MaxHp);
        Assert.Equal(77, digimon.MaxSp);
        Assert.Equal(79, digimon.Attack);
        Assert.Equal(69, digimon.Defense);
        Assert.Equal(68, digimon.Intelligence);
        Assert.Equal(95, digimon.Speed);
        Assert.Equal(590, digimon.CurrentHp);
        Assert.Equal(77, digimon.CurrentSp);
    }

    [Fact]
    public void ParseDigimon_AttributeThunder_BecomesElectric()
    {
        // Arrange
        string[] lines = [DigimonHeader, "34,Elecmon,Rookie,Data,Thunder,4,1,1050,90,95,79,91,82"];

        // Act
        Digimon digimon = Assert.Single(CsvReader.ParseDigimon(lines));

        // Assert
        Assert.Equal("Electric", digimon.Attribute);
    }

    [Fact]
    public void ParseMoves_OneLineAfterTheHeader_GivesTheMove()
    {
        // Arrange
        string[] lines =
        [
            "Move,SP Cost,Type,Power,Attribute,Inheritable,Description",
            "Wolkenapalm I,3,Physical,65,Fire,Yes,\"Physical attack, 65 Fire damage to one foe. 95% accuracy.\"",
        ];

        // Act
        Move move = Assert.Single(CsvReader.ParseMoves(lines));

        // Assert
        Assert.Equal("Wolkenapalm I", move.Name);
        Assert.Equal(3, move.SpCost);
        Assert.Equal("Physical", move.Type);
        Assert.Equal(65, move.Power);
        Assert.Equal("Fire", move.Attribute);
        Assert.True(move.Inheritable);
    }
}
