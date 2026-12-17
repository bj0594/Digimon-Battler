# Digimon Battler

A small terminal-based Digimon battle game made with C# and .NET.

Live demo in the browser: https://bj0594.github.io/Digimon-Battler/

## About

This project uses the DigiDB Digimon and Move datasets from CSV files.

The data is read into C# objects and queried with LINQ. Instead of making
a traditional data viewer, I used the dataset as the foundation for a
simple playable battle system.

The player chooses an Attribute, picks a Digimon, chooses an opponent and
then fights using available Moves. HP and SP are tracked throughout the
battle.

## How it works

The program starts by reading both CSV files with `CsvReader`. `ReadDigimon` and `ReadMoves` read the files, and `ParseDigimon` and `ParseMoves` turn the lines into objects.

The CSV rows are mapped to two models:

- `Digimon` — contains the Digimon's name, stage, Attribute and stats.
- `Move` — contains the Move's name, Attribute, type, power, SP cost and
  whether it is inheritable.

LINQ is used to filter and sort the data. For example:

List<string> attributes = digimonList
    .Select(digimon => digimon.Attribute)
    .Distinct()
    .OrderBy(attribute => attribute)
    .ToList();

`Where()` is used to find Digimon with a specific Attribute, valid
opponents, and Moves available to each Digimon.

`OrderBy()`, `Distinct()` and `Any()` are also used throughout the
application.

## Battle system

The battle system is handled by the `Battle` class.

Physical Moves use Attack and Magic Moves use Intelligence. Damage is
calculated from the attacker's stat, the Move's Power and the defender's
Defense.

A Move can only be used when the Digimon has enough SP.

The player can also view both Digimon's stats or flee from battle.

## Project structure

```text
Data/
├── DigiDB_digimonlist.csv
└── DigiDB_movelist.csv

Io/
├── BrowserKeys.cs
├── BufferTerminal.cs
├── ITerminal.cs
├── SystemTerminal.cs
└── Terminal.cs

Models/
├── Battle.cs
├── Digimon.cs
└── Move.cs

Views/
├── BattleView.cs
├── BattleView.EndScreens.cs
├── BattleView.Info.cs
└── BattleView.Rendering.cs

CsvReader.cs
DigimonBattlerApp.cs
Program.cs

DigimonBattler.Tests/       xUnit tests
DigimonBattler.Web/         the live demo (Blazor WebAssembly)
DigimonBattler.Web.Tests/   bUnit tests for the live demo
```

The main responsibilities are:

- `Program.cs` — reads the CSV files and starts the game in the terminal.
- `DigimonBattlerApp.cs` — controls the game and battle loop.
- `CsvReader.cs` — reads and maps the CSV files.
- `Digimon.cs` / `Move.cs` — data models.
- `Battle.cs` — battle and damage logic.
- `BattleView*.cs` — menus, input and terminal presentation.
- `Io/` — the terminal the game writes to (see Live demo in the browser).

## Program flow

```text
Read CSV files
      ↓
Choose Attribute
      ↓
Choose Digimon
      ↓
Choose opponent
      ↓
Confirm battle
      ↓
Filter available Moves
      ↓
Battle
      ↓
Victory / Defeat
      ↓
Play again or quit
```

## Data and LINQ

The project demonstrates several ways of working with the CSV dataset:

- `File.ReadAllLines()` reads the CSV files.
- `Split()` is used to separate CSV values.
- `Select()` retrieves properties from the dataset.
- `Where()` filters the data.
- `OrderBy()` sorts results.
- `Distinct()` removes duplicate Attributes.
- `Any()` checks whether matching data exists.

## Live demo in the browser

The same game runs in the browser at https://bj0594.github.io/Digimon-Battler/, published by `.github/workflows/pages.yml` on every push.

A browser has no console, and it cannot stop and wait for a key the way `Console.ReadKey` does. The game therefore writes to `Terminal` instead of `Console`:

- `ITerminal` has what the game needs from a terminal. Reading a key is async (`ReadKeyAsync`), and so is the pause in the hit animation (`PauseAsync`).
- In the terminal, `Program.cs` sets `Terminal.Current` to `SystemTerminal`, which is the real console.
- In the browser, the page sets it to `BufferTerminal`, which keeps the screen in memory. `TerminalView` shows it, and sends the keys from the keyboard to it through `BrowserKeys`.

`DigimonBattler.Web` does not copy the game. Its project file includes the same source files as the terminal application, except `Program.cs` and `SystemTerminal`. The two CSV files are built into the page, since a browser cannot read files from disk. On a touch screen, the page shows buttons for the arrow keys, `Enter` and `Esc`. Inside another page on a phone (the window on the portfolio site), they are left out: there the demo is only a preview, and a tap opens it on its own. Held sideways, the keys go to the right of the screen, and a script in `index.html` sets the text size, so the whole screen of the game fits beside them. Held upright, the keys stay at the bottom of the screen, and a line under them says that the text gets bigger sideways.

While the terminal has focus, the arrow keys, space and the page keys only go to the program, so they do not scroll the page around it, or the portfolio page around the window. A small script in `index.html` does this, so it has no .NET test. Click outside the terminal to use the keys on the page again.

## Testing

```bash
dotnet test DigimonBattler.slnx
```

`DigimonBattler.Tests` tests the CSV parsing, the screen in memory, the keys from the browser, and the game started against a `BufferTerminal`. `DigimonBattler.Web.Tests` tests the page with bUnit.

## Running the project

Make sure the CSV files are inside the `Data` folder and run:

```bash
dotnet run --project "Digimon Battler.csproj"
```

To run the live demo locally:

```bash
dotnet run --project DigimonBattler.Web
```