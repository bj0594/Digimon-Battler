namespace DigimonBattler.Io;

// What the game needs from a terminal: the same as Console, except that ReadKey is async,
// so the browser can wait for a key without stopping. PauseAsync is the pause in an animation.
public interface ITerminal
{
    void Write(string text);
    void WriteLine(string text);
    void WriteLine();
    void Clear();
    Task<ConsoleKeyInfo> ReadKeyAsync();
    Task PauseAsync(int milliseconds);
}
