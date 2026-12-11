namespace DigimonBattler.Io;

// A terminal that keeps the screen in memory, so the browser can show it
// and the tests can read it. The keys come in with Press.
public class BufferTerminal : ITerminal
{
    private readonly char[,] _characters;

    public BufferTerminal(int width, int height)
    {
        Width = width;
        Height = height;
        _characters = new char[height, width];
    }

    public int Width { get; }
    public int Height { get; }
    public int CursorLeft { get; private set; }
    public int CursorTop { get; private set; }

    // Raised when the game waits for a key or pauses: then the screen is ready to be shown.
    public event Action? ScreenReady;

    public void Write(string text) => throw new NotImplementedException();

    public void WriteLine(string text) => throw new NotImplementedException();

    public void WriteLine() => throw new NotImplementedException();

    public void Clear() => throw new NotImplementedException();

    public Task<ConsoleKeyInfo> ReadKeyAsync() => throw new NotImplementedException();

    public void Press(ConsoleKeyInfo key) => throw new NotImplementedException();

    public Task PauseAsync(int milliseconds) => throw new NotImplementedException();

    public string Line(int top) => throw new NotImplementedException();
}
