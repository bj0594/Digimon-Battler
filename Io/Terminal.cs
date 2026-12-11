namespace DigimonBattler.Io;

// The terminal the game writes to and reads from, used like Console.
// Program sets it to SystemTerminal, and the browser to a BufferTerminal.
public static class Terminal
{
    public static ITerminal Current { get; set; } = null!;

    public static void Write(string text) => Current.Write(text);

    public static void WriteLine(string text) => Current.WriteLine(text);

    public static void WriteLine() => Current.WriteLine();

    public static void Clear() => Current.Clear();

    public static Task<ConsoleKeyInfo> ReadKeyAsync() => Current.ReadKeyAsync();

    public static Task PauseAsync(int milliseconds) => Current.PauseAsync(milliseconds);
}
