using DigimonBattler.Io;

// Program reads both CSV files, and runs the game in the terminal.
// The game itself is in DigimonBattlerApp, so the browser can run the same code.
List<Digimon> digimonList =
    CsvReader.ReadDigimon(
        "Data/DigiDB_digimonlist.csv"
    );

List<Move> moveList =
    CsvReader.ReadMoves(
        "Data/DigiDB_movelist.csv"
    );

Terminal.Current = new SystemTerminal();

await DigimonBattlerApp.RunAsync(digimonList, moveList);
