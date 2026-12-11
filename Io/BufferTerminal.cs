namespace DigimonBattler.Io;

// A terminal that keeps the screen in memory, so the browser can show it
// and the tests can read it. The keys come in with Press.
public class BufferTerminal : ITerminal
{
    private readonly char[,] _characters;
    private readonly Queue<ConsoleKeyInfo> _keys = new();
    private TaskCompletionSource<ConsoleKeyInfo>? _waiting;

    public BufferTerminal(int width, int height)
    {
        Width = width;
        Height = height;
        _characters = new char[height, width];
        Fill();
    }

    public int Width { get; }
    public int Height { get; }
    public int CursorLeft { get; private set; }
    public int CursorTop { get; private set; }

    // Raised when the game waits for a key or pauses: then the screen is ready to be shown.
    public event Action? ScreenReady;

    public void Write(string text)
    {
        foreach (char character in text)
        {
            if (CursorLeft >= Width)
            {
                NewLine();
            }

            if (CursorTop >= Height)
            {
                return;
            }

            _characters[CursorTop, CursorLeft] = character;
            CursorLeft++;
        }
    }

    public void WriteLine(string text)
    {
        Write(text);
        NewLine();
    }

    public void WriteLine() => WriteLine("");

    public void Clear()
    {
        Fill();
        CursorLeft = 0;
        CursorTop = 0;
    }

    public Task<ConsoleKeyInfo> ReadKeyAsync()
    {
        if (_keys.Count > 0)
        {
            return Task.FromResult(_keys.Dequeue());
        }

        _waiting = new TaskCompletionSource<ConsoleKeyInfo>();
        ScreenReady?.Invoke();
        return _waiting.Task;
    }

    // A key from the keyboard in the browser. It goes to the game if it waits for one,
    // and otherwise waits in line until the game asks.
    public void Press(ConsoleKeyInfo key)
    {
        if (_waiting is null)
        {
            _keys.Enqueue(key);
            return;
        }

        TaskCompletionSource<ConsoleKeyInfo> waiting = _waiting;
        _waiting = null;
        waiting.SetResult(key);
    }

    // A pause in an animation: the frame so far is shown, then the game waits a moment.
    public Task PauseAsync(int milliseconds)
    {
        ScreenReady?.Invoke();
        return Task.Delay(milliseconds);
    }

    // The text on one line, without the spaces at the end.
    public string Line(int top)
    {
        char[] characters = new char[Width];
        for (int left = 0; left < Width; left++)
        {
            characters[left] = _characters[top, left];
        }

        return new string(characters).TrimEnd();
    }

    private void Fill()
    {
        for (int top = 0; top < Height; top++)
        {
            for (int left = 0; left < Width; left++)
            {
                _characters[top, left] = ' ';
            }
        }
    }

    private void NewLine()
    {
        CursorLeft = 0;
        CursorTop++;
    }
}
