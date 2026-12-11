namespace DigimonBattler.Io;

// The real console, for when the game runs in a terminal.
public class SystemTerminal : ITerminal
{
    public void Write(string text) => Console.Write(text);

    public void WriteLine(string text) => Console.WriteLine(text);

    public void WriteLine() => Console.WriteLine();

    public void Clear() => Console.Clear();

    public Task<ConsoleKeyInfo> ReadKeyAsync() => Task.FromResult(Console.ReadKey(true));

    public Task PauseAsync(int milliseconds) => Task.Delay(milliseconds);
}
