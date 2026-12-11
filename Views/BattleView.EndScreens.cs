using DigimonBattler.Io;

public static partial class BattleView
{
    private static readonly string[] VictoryTitle =
    {
        "██╗   ██╗██╗ ██████╗████████╗ ██████╗ ██████╗ ██╗   ██╗",
        "██║   ██║██║██╔════╝╚══██╔══╝██╔═══██╗██╔══██╗╚██╗ ██╔╝",
        "██║   ██║██║██║        ██║   ██║   ██║██████╔╝ ╚████╔╝",
        "╚██╗ ██╔╝██║██║        ██║   ██║   ██║██╔══██╗  ╚██╔╝",
        " ╚████╔╝ ██║╚██████╗   ██║   ╚██████╔╝██║  ██║   ██║",
        "  ╚═══╝  ╚═╝ ╚═════╝   ╚═╝    ╚═════╝ ╚═╝  ╚═╝   ╚═╝"
    };

    private static readonly string[] DefeatTitle =
    {
        "██████╗ ███████╗███████╗███████╗ █████╗ ████████╗",
        "██╔══██╗██╔════╝██╔════╝██╔════╝██╔══██╗╚══██╔══╝",
        "██║  ██║█████╗  █████╗  █████╗  ███████║   ██║",
        "██║  ██║██╔══╝  ██╔══╝  ██╔══╝  ██╔══██║   ██║",
        "██████╔╝███████╗██║     ███████╗██║  ██║   ██║",
        "╚═════╝ ╚══════╝╚═╝     ╚══════╝╚═╝  ╚═╝   ╚═╝"
    };


    // Displays the victory screen.
    public static async Task<bool> ShowVictoryScreenAsync()
    {
        return await ShowEndScreenAsync(VictoryTitle);
    }


    // Displays the defeat screen.
    public static async Task<bool> ShowDefeatScreenAsync()
    {
        return await ShowEndScreenAsync(DefeatTitle);
    }


    // Displays an end-of-battle screen and waits for the player's choice.
    private static async Task<bool> ShowEndScreenAsync(
        string[] title)
    {
        Terminal.Clear();

        Terminal.WriteLine();
        Terminal.WriteLine();

        foreach (string line in title)
        {
            Terminal.WriteLine(line);
        }

        Terminal.WriteLine();
        Terminal.WriteLine();

        Terminal.WriteLine(
            "                 Press ENTER to try again"
        );

        Terminal.WriteLine(
            "                 Press ESC to quit"
        );

        // Ignore all keys except ENTER and ESC.
        while (true)
        {
            ConsoleKey key =
                (await Terminal.ReadKeyAsync()).Key;

            if (key == ConsoleKey.Enter)
            {
                return true;
            }

            if (key == ConsoleKey.Escape)
            {
                Terminal.Clear();
                return false;
            }
        }
    }
}
